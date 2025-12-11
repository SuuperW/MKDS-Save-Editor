using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace MKDS_Save_Editor
{
	public partial class Form1 : Form
	{
		private SaveFileMKDS? file1 = null;
		private string defaultPath = "C:\\Users\\W\\Documents\\BizHawkFiles\\Saves\\GhostTasBkts\\ILs";

		private static readonly string[] CourseNames = new string[]
		{
			"Figure Eight Circuit", "Yoshi Falls", "Cheep Cheep Beach", "Luigi's Mansion",
			"Desert Hills", "Delfino Square", "Waluigi Pinball", "Shroom Ridge",
			"DK Pass", "Tick-Tock Clock", "Mario Circuit", "Airship Fortress",
			"Wario Stadium", "Peach Gardens", "Bowser Caslte", "Rainbow Road",
			// Retro
			"SNES Mario Circuit 1", "N64 Moo Moo Farms", "GBA Peach Circuit", "GCN Luigi Circuit",
			"SNES Donut Plains 1", "N64 Frappe Snowland", "GBA Bowser Castle 2", "CGN Baby Park",
			"SNES Koopa Beach 2", "N64 Choco Mountain", "GBA Luigi Circuit", "GCN Mushroom Bridge",
			"SNES Choco Island 2", "N64 Banshee Boardwalk", "GBA Sky Garden", "GCN Yoshi Circuit",
			// Battle
			"b1", "b2", "b3",
			"b4", "b5", "b6",
			// Unused
			"GCN Mario Circuit", "Luigi Course", "Dokan Course", "Test1 Course",
			"Nokonoko Course", "Test Circle", "", "",
			// Missions
			"Frozen Bully State", "Eyerock State", "King Boo Stage", "Wiggle Stage",
			// Cutscene
			"Award", "Staff Roll", "Staff Roll 2",
		};
		private static readonly string[] Characters = new string[]
		{
			"Mario", "DK", "Toad", "Bowser",
			"Peach", "Wario", "Yoshi", "Luigi",
			"Dry Bones", "Daisy", "Waluigi", "ROB",
			"Shy Guy", "???", "???", "???",
		};
		private static readonly string[] Karts = new string[]
		{
			"Standard Mario", "Shooting Star", "B Dasher",
			"Standard DK", "Wildlife", "Rambi Rider",
			"Standard Toad", "Mushmellow", "4-Wheel Cradle",
			"Standard Bowser", "Hurricane", "Tyrant",
			"Standard Peach", "Light Tripper", "Royale",
			"Standard Wario", "Brute", "Dragonfly",
			"Standard Yoshi", "Egg 1", "Cucumber",
			"Standard Luigi", "Poltergust 4000", "Streamliner",
			"Standard Dry Bones", "Dry Bomber", "Banisher",
			"Standard Daisy", "Light Dance", "Power Flower",
			"Standard Waluigi", "Gold Mantis", "Zipper",
			"Standard R.O.B.", "ROB-BLS", "ROB-LGS",
		};
		public static readonly int[] GameIdToOrderedId = new int[]
		{
			-1, 31, 37, 38, 39, -1, 6, 12,
			40, 23, 16, 17, 22, 18, 19, 24,
			21, 9, 3, 11, 0, 41, 1, 29,
			7, 10, 13, 4, 5, 15, 8, 2,
			14, 6, 12, 20, 25, 26, 27, 28,
			30, 32, 32, 32, 32, 32, 32, 32,
			44, 45, 46, 47, 48, 49, 50, -1,
		};

		private static string GetCharacter(int id)
		{
			if (id < 0 || id >= Characters.Length)
				return "invalid";
			else
				return Characters[id];
		}

		private static string GetKart(int id)
		{
			if (id < 0 || id >= Karts.Length)
				return "invalid";
			else
				return Karts[id];
		}

		public Form1()
		{
			InitializeComponent();
		}

		private SaveFileDialog DefaultSfd()
		{
			return new SaveFileDialog()
			{
				InitialDirectory = defaultPath,
				DefaultExt = ".bin",
				Filter = "Binary Files (bin)|*.bin",
			};
		}

		private SaveFileMKDS? GetSaveFileFromUser()
		{
			OpenFileDialog ofd = new OpenFileDialog()
			{
				InitialDirectory = defaultPath,
			};
			if (ofd.ShowDialog() == DialogResult.Cancel)
				return null;

			string path = ofd.FileName;
			return new SaveFileMKDS(path);
		}

		private void btnMenuOpenFile_Click(object sender, EventArgs e)
		{
			file1 = GetSaveFileFromUser();
			if (file1 == null)
			{
				fileLabel.Text = "Laoded file: None";
				file1Panel.Enabled = false;
			}
			else
			{
				fileLabel.Text = $"Loaded file: {Path.GetFileName(file1.path)}";
				file1Panel.Enabled = true;
			}
			numGhostId1_ValueChanged(sender, null);
		}
		private void menuSaveAs_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("No file has been loaded.");
				return;
			}

			SaveFileDialog sfd = new SaveFileDialog() { InitialDirectory = defaultPath };
			if (sfd.ShowDialog() == DialogResult.Cancel) return;

			file1.Save(sfd.FileName);
		}

		private void saveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("No file has been loaded.");
				return;
			}
			file1.Save();
		}

		// Ghosts
		private byte[]? GetGhostById(int id)
		{
			if (file1 == null) return null;
			if (id < 32)
				return file1.GetNormalGhostData(id);
			else
				return file1.GetDownloadGhostData(id - 32);
		}
		public byte[]? GiveGhostEmblem(byte[] ghost, byte[] emblem)
		{
			if (ghost.Length == 0xe00)
			{
				byte[] newGhost = new byte[0x1000];
				Array.Copy(ghost, 0, newGhost, 0, 0x30);
				Array.Copy(ghost, 0x30, newGhost, 0x230, 0xe00 - 0x30);
				Array.Copy(Encoding.ASCII.GetBytes("NKDG"), 0, newGhost, 0, 4);
				ghost = newGhost;
			}
			if (ghost.Length != 0x1000 || emblem.Length != 0x300)
			{
				MessageBox.Show("Invalid data.");
				return null;
			}

			Array.Copy(emblem, 8, ghost, 0x30, 0x200);
			SavEncryptor.UpdateChecksum(ghost);
			return ghost;
		}

		private string FormatGhostData(byte[] data)
		{
			GhostData parsed = new GhostData(data);
			StringBuilder sb = new StringBuilder();
			sb.Append($"{CourseNames[GameIdToOrderedId[parsed.courseId]]}\n");
			sb.Append($"Name: {parsed.name}\n");
			sb.Append($"{Characters[parsed.characterId]} on {Karts[parsed.kartId]}\n");
			sb.Append($"Time: {parsed.totalTime}\n");

			for (int i = 0; i < parsed.lapTimes.Length; i++)
			{
				sb.Append($"Lap: {i+1}: {parsed.lapTimes[i]}\n");
			}
			//for (int i = 0; i < parsed.extraData.Length; i++)
			//{
			//	sb.Append(parsed.extraData[i].ToString("X2")).Append(' ');
			//}

			return sb.ToString();
		}

		private void numGhostId1_ValueChanged(object? sender, EventArgs? e)
		{
			if (file1 == null)
			{
				lblDetails1.Text = "No ghost.";
				return;
			}

			byte[]? data = GetGhostById((int)numGhostId1.Value);
			if (data == null)
			{
				lblDetails1.Text = "No ghost.";
			}
			else
			{
				lblDetails1.Text = FormatGhostData(data);
			}
		}

		private void btnLoadGhostPersonal_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("Load a file first.");
				return;
			}

			OpenFileDialog ofd = new OpenFileDialog() { InitialDirectory = defaultPath };
			if (ofd.ShowDialog() == DialogResult.Cancel)
				return;

			byte[] source = File.ReadAllBytes(ofd.FileName);
			int id = new GhostData(source).courseId;
			id = GameIdToOrderedId[id];
			Result<bool> r = file1.SetNormalGhostData(id, source);
			if (r.error != null)
				MessageBox.Show(r.error.Message);
		}

		private void btnLoadGhostDownloaded_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("Load a file first.");
				return;
			}

			OpenFileDialog ofd = new OpenFileDialog() { InitialDirectory = defaultPath };
			if (ofd.ShowDialog() == DialogResult.Cancel)
				return;

			byte[] source = File.ReadAllBytes(ofd.FileName);
			if (Encoding.ASCII.GetString(source, 0, 2) == "NK")
				SavEncryptor.UpdateChecksum(source);
			Result<bool> r = file1.WriteGhostAsDownloaded(source, null);
			if (r.error != null)
				MessageBox.Show(r.error.Message);
		}

		private void btnSaveGhost_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("Load a file first.");
				return;
			}
			byte[]? data = GetGhostById((int)numGhostId1.Value);
			if (data == null)
			{
				MessageBox.Show("Ghost data is invalid.");
				return;
			}
			byte[]? ed = file1.GetEmblemData();
			if (ed == null)
			{
				MessageBox.Show("File has invalid emblem.");
				return;
			}
			data = GiveGhostEmblem(data, ed);
			if (data == null) throw new Exception("The shouldn't happen.");

			SaveFileDialog sfd = DefaultSfd();
			if (sfd.ShowDialog() != DialogResult.Cancel)
				File.WriteAllBytes(sfd.FileName, data);
		}

		private void btnDeleteGhost_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("Load a file first.");
				return;
			}

			int id = (int)numGhostId1.Value;
			if (id < 32)
				file1.DeletePersonalGhost(id);
			else
				file1.DeleteDownloadedGhost(id - 32);

			numGhostId1_ValueChanged(sender, null);
		}


		// Emblems
		private void btnSaveEmblem_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("Load a file first.");
				return;
			}
			byte[]? data = file1.GetEmblemData();
			if (data == null)
			{
				MessageBox.Show("Emblem data is invalid.");
				return;
			}

			SaveFileDialog sfd = DefaultSfd();
			if (sfd.ShowDialog() != DialogResult.Cancel)
				File.WriteAllBytes(sfd.FileName, data);
		}

		private void exportEmblemToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("No file has been loaded.");
				return;
			}
			byte[]? emblem = file1.GetEmblemData();
			if (emblem == null)
			{
				MessageBox.Show("File has invalid emblem data.");
				return;
			}

			SaveFileDialog sfd = DefaultSfd();
			if (sfd.ShowDialog() == DialogResult.Cancel) return;

			File.WriteAllBytes(sfd.FileName, emblem);
		}

		private void importEmblemToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (file1 == null)
			{
				MessageBox.Show("No file has been loaded.");
				return;
			}
			OpenFileDialog ofd = new OpenFileDialog() { InitialDirectory = defaultPath };
			if (ofd.ShowDialog() == DialogResult.Cancel) return;

			byte[] emblem = File.ReadAllBytes(ofd.FileName);
			if (!file1.WriteEmblemData(emblem))
			{
				MessageBox.Show("Invalid emblem data.");
				return;
			}
		}
	}
}
