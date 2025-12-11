using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKDS_Save_Editor
{
	internal class GhostData
	{
		public bool isDownloaded;
		public string name;
		public int courseId;
		public int characterId;
		public int kartId;

		public string totalTime;
		public string[] lapTimes;

		public byte[]? emblem;
		public byte[] extraData;

		public GhostData(byte[] data)
		{
			if (data.Length == 0xe00)
				isDownloaded = false;
			else if (data.Length == 0x1000)
			{
				isDownloaded = true;
				emblem = new byte[0x200];
				Array.Copy(data, 0x30, emblem, 0, 0x200);
			}
			else
				throw new Exception("Invalid ghost data.");

			name = Encoding.Unicode.GetString(data, 0xC, 0x14).Replace("\0", "");
			characterId = data[0x04] & 0xf;
			kartId = (BitConverter.ToUInt16(data, 4) >> 4) & 0x3f;
			courseId = (BitConverter.ToInt32(data, 4) >> 10) & 0x3f;
			totalTime = FormatTotalTime(data, 9); // This isn't right at all.
			lapTimes = new string[5];
			int lap = 0;
			while ((BitConverter.ToUInt32(data, 0x20 + lap * 3) & 0x00ffffff) != 0 && lap < 5)
			{
				// Time is kinda big-endian, but seconds and milliseconds are separate bits
				lapTimes[lap] = FormatLapTime(data, 0x20 + lap * 3);
				lap++;
			}
			if (lap == 3)
				Array.Resize(ref lapTimes, 3);

			extraData = new byte[8];
			Array.Copy(data, 4, extraData, 0, 8);
		}

		// It's strange, but yes these two formats are different!
		private static string FormatLapTime(byte[] data, int index)
		{
			int ms = data[index + 2] | ((data[index + 1] & 0x03) << 8);
			int seconds = ((data[index + 1] & 0xfd) >> 2) | ((data[index] & 1) << 6); // 7 bits??
			int minutes = data[index] >> 1;
			return $"{minutes}:{seconds:D2}:{ms:D3}";
		}
		private static string FormatTotalTime(byte[] data, int index)
		{
			int ms = ((data[index + 1] & 0xC0) >> 6) | (data[index + 2] << 2);
			int seconds = ((data[index] & 0x80) >> 7) | ((data[index + 1] & 0x3F) << 1);
			int minutes = data[index] & 0x7F;
			return $"{minutes}:{seconds:D2}:{ms:D3}";
		}


	}
}
