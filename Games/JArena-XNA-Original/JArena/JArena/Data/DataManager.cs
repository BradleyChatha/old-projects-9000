using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

using JArena.Controls;

namespace JArena.Data
{
    internal struct Data
    {
        internal String Name;
        internal byte[] bData;

        internal Texture2D ToImage(GraphicsDevice g)
        {
            return DataManager.DataToTexture(this, g);
        }

        internal String ToString()
        {
            return ASCIIEncoding.ASCII.GetString(bData);
        }
    }

    internal struct Dimension
    {
        internal int Width;
        internal int Height;
    }

    internal class DataManager
    {
        internal static void CompileData()
        {
            String[] Directories = Directory.GetDirectories(Global.Resource_Folder);

            foreach (String s in Directories)
            {
                String[] Make = File.ReadAllLines(s + "//make.m");

                using (FileStream fs = new FileStream(Global.Data_Folder + "//" + GetName(s) + ".str", FileMode.Create))
                {
                     using (FileStream fs2 = new FileStream(Global.Data_Folder + "//" + GetName(s) + ".lk", FileMode.Create))
                    {
                        using (BinaryWriter bw = new BinaryWriter(fs))
                        {
                            using (BinaryWriter bw2 = new BinaryWriter(fs2))
                            {
                                foreach (String s2 in Make)
                                {
                                    String[] Data = new String[2] { s2.Split('|')[0].Trim(), s2.Split('|')[1].Trim() };

                                    if (Data[0].StartsWith("#")) // Comment
                                    {
                                        continue;
                                    }

                                    bw2.Write((ushort)0x0D3);
                                    bw2.Write(Data[1]);
                                    bw2.Write(bw.BaseStream.Position);

                                    if (Data[0].StartsWith("//")) // If it's a file
                                    {
                                        byte[] Temp = File.ReadAllBytes(s + Data[0]);
                                        bw.Write(Temp.Length);
                                        bw.Write(Temp);
                                        Temp = null;
                                    }

                                    if (Data[0].StartsWith("$")) // String
                                    {
                                        byte[] Temp = ASCIIEncoding.ASCII.GetBytes(Data[0].Trim().Trim('$'));
                                        bw.Write(Temp.Length);
                                        bw.Write(Temp);
                                        Temp = null;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        static String GetName(String input)
        {
            return input.Split('\\').Last();
        }

        internal static Dictionary<String, Data> LoadData(String strlk, params String[] keys)
        {
            Dictionary<String, int> Positions = new Dictionary<String, int>();
            Dictionary<String, Data> ToReturn = new Dictionary<String, Data>();

            using (BinaryReader br = new BinaryReader(File.OpenRead(Global.Data_Folder + "//" + strlk + ".lk")))
            {
                try
                {
                    while (true)
                    {
                        while (true)
                        {
                            if (br.ReadUInt16() == 0x0D3)
                            {
                                break;
                            }
                        }

                        Positions.Add(br.ReadString(), br.ReadInt32());
                    }
                }
                catch (EndOfStreamException e)
                {

                }
            }

            using (BinaryReader br = new BinaryReader(File.OpenRead(Global.Data_Folder + "//" + strlk + ".str")))
            {
                foreach (String s in keys)
                {
                    br.BaseStream.Position = Positions[s];

                    Data New = new Data();
                    New.Name = s;
                    New.bData = br.ReadBytes(br.ReadInt32());

                    ToReturn.Add(New.Name, New);
                }
            }

            return ToReturn;
        }

        internal static Texture2D DataToTexture(Data ToConvert, GraphicsDevice graphics)
        {
            Dimension Temp = GetImageDimension(ToConvert.bData);
            
            using(MemoryStream ms = new MemoryStream(ToConvert.bData))
            {
                return Texture2D.FromStream(graphics, ms, Temp.Width, Temp.Height, false);
            }
        }

        static Dimension GetImageDimension(byte[] data)
        {
            Dimension ToReturn = new Dimension();

            using (MemoryStream ms = new MemoryStream(data))
            {
                Bitmap Temp = new Bitmap(ms);
                ToReturn.Height = Temp.Height;
                ToReturn.Width = Temp.Width;
                Temp = null;
            }

            return ToReturn;
        }

        internal static void CCWriteCharacterData(Dictionary<String, Control> Controls)
        {
            if (!Directory.Exists(Global.Save_Folder))
            {
                Directory.CreateDirectory(Global.Save_Folder);
            }

            using (FileStream fs = new FileStream(Global.Save_Folder + "//" + CHelper.Get_Textbox_Value(Controls["txt_Name"]) + ".plr", FileMode.Create))
            {
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(Global.Version);
                    bw.Write(CHelper.Get_Textbox_Value(Controls["txt_Name"]));
                    bw.Write(Convert.ToUInt32(CHelper.Get_Valuebox_Value(Controls["valuebox_str"])));
                    bw.Write(Convert.ToUInt32(CHelper.Get_Valuebox_Value(Controls["valuebox_int"])));
                    bw.Write(Convert.ToUInt32(CHelper.Get_Valuebox_Value(Controls["valuebox_dex"])));
                    bw.Write(Convert.ToUInt32(CHelper.Get_Valuebox_Value(Controls["valuebox_end"])));
                    bw.Write(Convert.ToUInt32(CHelper.Get_Valuebox_Value(Controls["valuebox_luk"])));
                }
            }
        }
    }
}
