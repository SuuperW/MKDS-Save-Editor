using System;
using System.Drawing.Printing;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MKDS_Save_Editor
{
	internal class SavEncryptor
	{
		/* 
		The masks are at:
		0x02154694, len 0x1d
		0x02154648, len 0x13
		0x021545d8, len 0x0B
		0x02154604, len 0x11
		 */

		static uint[] mask1 = new uint[] {
			0xC0A2CFB9, 0xFCA4F59A, 0xD87E2588, 0xB615DD30,
			0xEACC91EE, 0xB6A8F95D, 0x7BD8B080, 0xCEC11555,
			0x59CEF8CE, 0xFFF88DB3, 0xA867F2A3
		};
		static uint[] mask2 = new uint[] {
			0x54E85EA2, 0xDE7CE656, 0xD25261B4, 0x401D1EC4,
			0x220DECE2, 0x1F0CF6F4, 0x7176B2A6, 0x58D602EC,
			0x859D5B49, 0xE5258B0C, 0xB31A2910, 0x2DDE04B1,
			0xEEEFA031, 0x5B852490, 0x44AD6965, 0x8E3206A5,
			0x5E22B868
		};
		static uint[] mask3 = new uint[] {
			0x83F3E485, 0x1F854511, 0x33FAE87B, 0xA6949A1E,
			0xDB1DA3C5, 0xD5986A2F, 0xAF6CC662, 0xFB04BD0F,
			0x573F3084, 0xDFB9A74F, 0xF60A05B6, 0xDF57E7C7,
			0x11723659, 0x8EAE9859, 0xE08EB664, 0xD310802A,
			0x498B2FA5, 0x555452F1, 0xE5575C26
		};
		// This one is set to a potentially non-zero value at the start.
		static uint[] mask4 = new uint[] {
			0xB6F2BA0C, 0x1A88BEF7, 0x0DDC276B, 0xB000F810,
			0x6D254A35, 0x4C69572C, 0x0E49CFC2, 0xA4391D94,
			0x98E199E1, 0x10F88349, 0xA7CCE380, 0xF4287C11,
			0x93857987, 0xF1F1171F, 0x3487B1FA, 0x65B88727,
			0xA1711A9C, 0x2338B1FE, 0xF742B4DF, 0xA33235EC,
			0x5350D303, 0xC9C1BE55, 0xC4FD2E1D, 0x8039E1DB,
			0xB6386F71, 0x34CBB389, 0x1224001A, 0x59CDEA11,
			0x5371F238
		};

		public static bool DecryptInPlace(byte[] data, uint magic, int beginAt = 0)
		{
			uint sectionMagic = BitConverter.ToUInt32(data, beginAt);
			int m4 = 0;
			while (m4 < mask4.Length)
			{
				if (magic == (sectionMagic ^ (mask4[m4] + mask1[0] + mask2[0] + mask3[0])))
					break;
				m4++;
			}

			// Encryption/decryption is the same thing: xor all the bytes
			return EncryptInPlace(data, m4, beginAt);
		}

		public static bool EncryptInPlaceWithChecksum(byte[] data, int beginAt = 0)
		{
			// Update checksum
			data[data.Length - 1] = 0;
			data[data.Length - 2] = 0;
			data[data.Length - 3] = 0;
			data[data.Length - 4] = 0;
			ushort checksum = Checksum(data);
			checksum = (ushort)(checksum << 8 | checksum >> 8);
			BitConverter.GetBytes(checksum).CopyTo(data, data.Length - 2);

			return EncryptInPlace(data, 0, beginAt);
		}

		private static bool EncryptInPlace(byte[] data, int m4, int beginAt = 0)
		{
			if (m4 < 0 || m4 >= mask4.Length)
				return false;

			int m1 = 0;
			int m2 = 0;
			int m3 = 0;
			for (int i = beginAt; i < data.Length; i += 4)
			{
				uint v = BitConverter.ToUInt32(data, i);
				BitConverter.GetBytes(v ^ (mask1[m1] + mask2[m2] + mask3[m3] + mask4[m4])).CopyTo(data, i);

				if (++m1 >= mask1.Length)
				{
					m1 = 0;
					if (++m2 >= mask2.Length)
					{
						m2 = 0;
						if (++m3 >= mask3.Length)
						{
							m3 = 0;
							m4 = (++m4) % mask4.Length;
						}
					}
				}
			}
			return true;
		}

		public static byte[]? DecryptCopy(byte[] data, uint magic)
		{
			byte[] newData = new byte[data.Length];
			Array.Copy(data, newData, data.Length);
			if (DecryptInPlace(newData, magic))
				return newData;
			else
				return null;
		}

		public static byte[]? EncryptCopyWithChecksum(byte[] data, int beginAt = 0, int m4 = 0)
		{
			byte[] newData = new byte[data.Length];
			Array.Copy(data, newData, data.Length);
			if (EncryptInPlaceWithChecksum(newData, beginAt))
				return newData;
			else
				return null;
		}

		public static ushort Checksum(byte[] data)
		{
			ushort c = 0;
			for (int i = 0; i < data.Length; i++)
			{
				for (int b = 0; b < 8; b++)
				{
					bool f = (c & 0x8000) != 0;
					c = (ushort)(c << 1);
					if (f) c = (ushort)(c ^ 0x1021);
					c = (ushort)(c ^ ((data[i] >> (7 - b)) & 1));
				}
			}
			return c;
		}
		private static ushort ChecksumZero(byte[] data)
		{
			ushort c = 0;
			byte b1 = data[data.Length - 4];
			byte b2 = data[data.Length - 3];
			data[data.Length - 4] = 0;
			data[data.Length - 3] = 0;
			for (int i = 0; i < data.Length; i++)
			{
				for (int b = 0; b < 8; b++)
				{
					bool f = (c & 0x8000) != 0;
					c = (ushort)(c << 1);
					if (f) c = (ushort)(c ^ 0x1021);
					c = (ushort)(c ^ ((data[i] >> (7 - b)) & 1));
				}
			}
			data[data.Length - 4] = b1;
			data[data.Length - 3] = b2;
			return c;
		}

		public static void UpdateChecksum(byte[] data)
		{
			// Update checksum
			data[data.Length - 1] = 0;
			data[data.Length - 2] = 0;
			data[data.Length - 3] = 0;
			data[data.Length - 4] = 0;
			ushort checksum = Checksum(data);
			data[data.Length - 1] = (byte)(checksum & 0xff);
			data[data.Length - 2] = (byte)(checksum >> 8);
		}

		public static bool Validate(byte[]? data, uint magic = 0)
		{
			if (data == null) return false;
			if (magic != 0 && BitConverter.ToUInt32(data, 0) != magic)
			{
				// It is (probably) encrypted.
				byte[]? d = DecryptCopy(data, magic);
				if (d == null) return false;
				return ChecksumZero(d) == 0;
			}
			else
				return ChecksumZero(data) == 0;
		}

		public static byte[]? ValidateAndEncrypt(byte[] data, uint magic)
		{
			if (BitConverter.ToUInt32(data, 0) != magic)
			{
				// It is already encrypted.
				if (!Validate(data, magic))
					return null;
				return data;
			}
			else if (!Validate(data, magic))
				return null;
			else
			{
				// This should never fail.
				byte[]? e = EncryptCopyWithChecksum(data);
				if (e == null) return null;
				else return e;
			}
		}

		public static byte[]? ValidateAndDecrypt(byte[] data, uint magic)
		{
			if (BitConverter.ToUInt32(data, 0) != magic)
			{
				// It is encrypted.
				byte[]? d = DecryptCopy(data, magic);
				if (!Validate(d))
					return null;
				else
					return d;
			}
			else if (!Validate(data))
				return null;
			else
				return data;
		}

		public static string Test(uint v)
		{
			uint[] t = new uint[mask4.Length];
			for (int i = 0; i < t.Length; i++)
			{
				t[i] = v ^ (mask4[i] + 0x997f12e0);
			}

			string ret = "";
			for (int i = 0; i < t.Length; i++)
			{
				ret += t[i].ToString("X") + ", ";
				if (i % 8 == 0)
					ret += "\n";
			}

			return ret;
		}

	}
}
