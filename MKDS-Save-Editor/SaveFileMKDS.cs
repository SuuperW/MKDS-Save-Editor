using System;
using System.Text;
using System.IO;
using System.Reflection.Metadata.Ecma335;

namespace MKDS_Save_Editor
{
	class SaveFileMKDS
	{
		private static readonly uint GhostSectionMagic = BitConverter.ToUInt32(Encoding.ASCII.GetBytes("NKPG"));
		private static readonly uint DownloadGhostSectionMagic = BitConverter.ToUInt32(Encoding.ASCII.GetBytes("NKDG"));
		private static readonly uint EmblemMagic = BitConverter.ToUInt32(Encoding.ASCII.GetBytes("NKEM"));
		private static readonly uint SaveHeaderMagic = BitConverter.ToUInt32(Encoding.ASCII.GetBytes("NKSY"));

		public readonly string path;
		private readonly byte[] data;

		public SaveFileMKDS(string path)
		{
			this.path = path;
			this.data = File.ReadAllBytes(path);
			if (Encoding.ASCII.GetString(this.data, 0, 8) != "MKDSSV10")
				throw new Exception("Invalid save file.");
		}

		public void Save(string? path = null)
		{
			path ??= this.path;

			File.WriteAllBytes(path, this.data);
		}

		private const int emblemBegin = 0x100;
		private const int emblemSectionSize = 0x300;
		private const int emblemImageSize = 0x200;
		public byte[]? GetEmblemData()
		{
			byte[]? emblemData = new byte[0x300];
			Array.Copy(this.data, emblemBegin, emblemData, 0, emblemData.Length);
			if (!SavEncryptor.DecryptInPlace(emblemData, EmblemMagic)) return null;
			return emblemData;
		}

		public bool WriteEmblemData(byte[] data)
		{
			if (data.Length != emblemSectionSize) return false;
			byte[]? e = SavEncryptor.ValidateAndEncrypt(data, EmblemMagic);
			if (e == null) return false;
			Array.Copy(e, 0, this.data, emblemBegin, emblemSectionSize);
			return true;
		}

		private const int ghostsAddr = 0xaf00;
		private const int ghostSize = 0xe00;
		public byte[]? GetNormalGhostData(int courseId)
		{
			if (courseId < 0 || courseId > 31)
				return null;

			int addr = ghostsAddr + ghostSize * courseId;
			byte[] ghostData = new byte[ghostSize];
			Array.Copy(this.data, addr, ghostData, 0, ghostSize);
			if (!SavEncryptor.DecryptInPlace(ghostData, GhostSectionMagic))
				return null;

			// I don't know why these get set to 0.
			ghostData[ghostData.Length - 3] = 0;
			ghostData[ghostData.Length - 4] = 0;
			if (SavEncryptor.Checksum(ghostData) == 0)
				return ghostData;
			else
				return null;
		}

		public byte[]? GetNormalGhostDataEncrypted(int courseId)
		{
			if (courseId < 0 || courseId > 31)
				return null;

			int addr = ghostsAddr + ghostSize * courseId;
			byte[] ghostData = new byte[ghostSize];
			Array.Copy(this.data, addr, ghostData, 0, ghostSize);
			return ghostData;
		}

		public Result<bool> SetNormalGhostData(int courseId, byte[] data)
		{
			if (courseId < 0 || courseId > 31)
				return Result.Error("Invalid parameters.");

			if (data.Length == downloadGhostSize)
			{
				byte[]? d = SavEncryptor.ValidateAndDecrypt(data, DownloadGhostSectionMagic);
				if (d == null)
					return Result.Error("Invalid ghost data.");
				data = new byte[ghostSize];
				Array.Copy(d, 0, data, 0, 0x30);
				Array.Copy(d, 0x30 + emblemImageSize, data, 0x30, ghostSize - 0x30);
				BitConverter.TryWriteBytes(data, GhostSectionMagic);
				SavEncryptor.UpdateChecksum(data);
			}
			if (data.Length == ghostSize)
			{
				// Encrypt?
				byte[]? e = SavEncryptor.ValidateAndEncrypt(data, GhostSectionMagic);
				if (e == null)
					return Result.Error("Invalid ghost data.");
				data = e;
			}
			else
				return Result.Error("Invalid ghost data.");

			Array.Copy(data, 0, this.data, ghostsAddr + ghostSize * courseId, data.Length);
			return new Result<bool>(true);
		}

		private const int downloadGhostsAddr = 0x26f00;
		private const int downloadGhostSize = ghostSize + emblemImageSize;

		public byte[]? GetDownloadGhostData(int ghostId)
		{
			if (ghostId < 0 || ghostId > 9)
				return null;

			int addr = downloadGhostsAddr + downloadGhostSize * ghostId;
			byte[] ghostData = new byte[downloadGhostSize];
			Array.Copy(this.data, addr, ghostData, 0, downloadGhostSize);
			if (!SavEncryptor.DecryptInPlace(ghostData, DownloadGhostSectionMagic))
				return null;

			// I don't know why these get set to 0.
			ghostData[ghostData.Length - 3] = 0;
			ghostData[ghostData.Length - 4] = 0;
			if (SavEncryptor.Checksum(ghostData) == 0)
				return ghostData;
			else
				return null;
		}

		public byte[]? GetHeader()
		{
			byte[] header = new byte[0x100];
			Array.Copy(this.data, 0, header, 0, header.Length);
			if (!SavEncryptor.DecryptInPlace(header, SaveHeaderMagic, 8))
				return null;
			header[header.Length - 3] = 0;
			header[header.Length - 4] = 0;
			if (SavEncryptor.Checksum(header) == 0)
				return header;
			else
				return null;
		}

		public bool WriteHeader(byte[] data)
		{
			if (data.Length != 0x100) return false;
			byte[]? encrypted = SavEncryptor.EncryptCopyWithChecksum(data, 8);
			if (encrypted == null) return false;
			Array.Copy(encrypted, 0, this.data, 0, 0x100);
			return true;
		}

		public Result<bool> WriteGhostAsDownloaded(byte[] ghostData, byte[]? emblemData)
		{
			if (ghostData.Length == ghostSize)
			{
				emblemData ??= GetEmblemData();
				byte[]? t = SavEncryptor.ValidateAndDecrypt(ghostData, GhostSectionMagic);
				if (t == null) return Result.Error("Invalid ghost data.");
				ghostData = t;
			}
			else if (ghostData.Length == downloadGhostSize)
			{
				byte[]? t = SavEncryptor.ValidateAndDecrypt(ghostData, DownloadGhostSectionMagic);
				if (t == null) return Result.Error("Invalid ghost data.");
				ghostData = t;
			}
			Array.Copy(BitConverter.GetBytes(DownloadGhostSectionMagic), 0, ghostData, 0, 4);

			if (emblemData != null)
			{
				byte[]? t = SavEncryptor.ValidateAndDecrypt(emblemData, EmblemMagic);
				if (t == null) return Result.Error("Invalid emblem data.");
				emblemData = t;
			}

			byte[]? header = GetHeader();
			if (header == null) return Result.Error("Save file is invalid.");

			uint dlGhostFlags = BitConverter.ToUInt32(header, 0x2A);
			int id = 0;
			while ((dlGhostFlags & (1 << id)) != 0 && id < 9)
				id += 1;
			if (id > 9) return Result.Error("Save file already has 10 downloaded ghosts.");
			dlGhostFlags = dlGhostFlags | (1u << id);
			Array.Copy(BitConverter.GetBytes(dlGhostFlags), 0, header, 0x2A, 4);
			WriteHeader(header);

			byte[] newGhost = new byte[downloadGhostSize];
			if (ghostData.Length == ghostSize)
			{
				if (emblemData == null) return Result.Error("Save file emblem data is invalid.");

				Array.Copy(ghostData, 0, newGhost, 0, 0x30);
				Array.Copy(emblemData, 0x8, newGhost, 0x30, emblemImageSize);
				Array.Copy(ghostData, 0x30, newGhost, 0x30 + emblemImageSize, ghostSize - 0x30);

			}
			else if (ghostData.Length == downloadGhostSize)
			{
				Array.Copy(ghostData, newGhost, newGhost.Length);
				if (emblemData != null)
					Array.Copy(emblemData, 0x8, newGhost, 0x30, emblemImageSize);
			}

			SavEncryptor.EncryptInPlaceWithChecksum(newGhost);
			int destAddr = downloadGhostsAddr + downloadGhostSize * id;
			Array.Copy(newGhost, 0, this.data, destAddr, newGhost.Length);
			return new(true);
		}

		public bool CopyGhostToDownload(int courseId)
		{
			byte[]? personalGhost = GetNormalGhostData(courseId);
			if (personalGhost == null) return false;

			byte[]? emblemData = GetEmblemData();
			if (emblemData == null) return false;

			return WriteGhostAsDownloaded(personalGhost, emblemData).error == null;
		}

		public void DeletePersonalGhost(int courseId)
		{
			if (courseId < 0 || courseId >= 32) return;

			int addr = ghostsAddr + ghostSize * courseId;
			byte[] empty = new byte[ghostSize];
			Array.Fill<byte>(empty, 0xff);
			Array.Copy(empty, 0, this.data, addr, ghostSize);
		}

		public void DeleteDownloadedGhost(int id)
		{
			if (id < 0 || id >= 10) return;

			// Ghost
			int addr = downloadGhostsAddr + downloadGhostSize * id;
			byte[] empty = new byte[downloadGhostSize];
			Array.Fill<byte>(empty, 0xff);
			Array.Copy(empty, 0, this.data, addr, downloadGhostSize);

			// Header
			byte[]? header = GetHeader();
			if (header == null) return;
			uint dlGhostFlags = BitConverter.ToUInt32(header, 0x2A);
			dlGhostFlags &= ~(dlGhostFlags & (1u << id));
			Array.Copy(BitConverter.GetBytes(dlGhostFlags), 0, header, 0x2A, 4);
			WriteHeader(header);
		}

		public void Test()
		{
			byte[] testData = new byte[0xf8];
			Array.Copy(this.data, 0x8, testData, 0, testData.Length);
			if (SavEncryptor.DecryptInPlace(testData, SaveHeaderMagic))
				File.WriteAllBytes("header.bin", testData);
		}
	}
}
