using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PvfCode.LoggerBase;
using PvfCode.Models.Options;
using PvfCode.Models.Pvf;
using PvfCode.Services.PvfParsingNew.CustomNotSectionFormat;
using PvfCode.Services.PvfParsingNew.CustomSectionFormat;
using Swordfish.NET.Collections.Auxiliary;
using System.Xml;

namespace PvfCode.Services.PvfParsingNew
{
    /// <summary>
    /// 新的解析器配置项
    /// </summary>
    public static class PraserInfoProviderConfiger
    {
        private static ConfigFileHotReloadWatcher? _hotReloadWatcher;

        public static string ConfigFilePath = System.IO.Path.Combine(AppSetting.AppBasePath, "ScriptFileParserConfiger.xml");
        public static Dictionary<string, Dictionary<string, List<CustomSectionFormatBase>>> Config { get; set; }

        /// <summary>
        /// 没有标签的格式化
        /// </summary>
        internal static List<KeyValuePair<string, CustomNotSectionFormatBase>> NotSectionFormatConfig { get; set; }

        private static Ilogger _Logger;

        private static Ilogger Logger
        {
            get
            {
                if (_Logger == null)
                {
                    _Logger = AppSetting.Instance.GetIlogger();
                }
                return _Logger;
            }
        }

        /// <summary>
        /// 初始刷解析器脚本配置
        /// </summary>
        public static bool Init(bool showErrDialog = true)
        {
            InitNotSectionFormatConfig();
            var logger = AppSetting.Instance.GetIlogger();
            Config = new();

            //若文件不存在则重新写出

            if (!System.IO.File.Exists(ConfigFilePath))
            {
                File.WriteAllText(ConfigFilePath, Resource1.ScriptFileParserConfiger);
            }
            //已经内置配置文件 故此还需要删除
            //if (File.Exists(ConfigFilePath))
            //{
            //    try
            //    {
            //        File.Delete(ConfigFilePath);
            //    }
            //    catch (Exception)
            //    {
            //    }
            //}
            try
            {
              

                XmlReaderSettings settings = new XmlReaderSettings();
                settings.IgnoreComments = true;
                XmlDocument xmlDocument = new XmlDocument();
                var stream = Utools.BytesHelper.StringToStream(lang.PraseInfo);
                XmlReader reader;
                if (!System.IO.File.Exists(ConfigFilePath))
                {
                    logger?.Error($"解析器读取失败 文件不存在：{ConfigFilePath}");
                    reader = XmlReader.Create(stream, settings);
                    //return false;
                }
                else
                {
                    // 否则读文件
                    reader = XmlReader.Create(ConfigFilePath, settings);
                }
                
                XmlDocument xml = new XmlDocument();

                xml.Load(reader);
                if (xml == null)
                {
                    return false;
                }

                #region NPC商店项目

                var npcShpDic = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[sell item]",
                        new List<CustomSectionFormatBase>()
                        {
                             new CustomSectionFormatNpcShp()
                        }
                    },
                    {
                        "[one a day item]",
                        new List<CustomSectionFormatBase>()
                        {
                             new CustomSectionFormatNpcShp()
                        }
                    },
                };
                Config.Add("*.shp", npcShpDic);

                #endregion NPC商店项目

                #region 副本 tbl的 [dungeon party balance]

                var Dungeon_tbl = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[dungeon party balance]",
                        new List<CustomSectionFormatBase>()
                        {
                             new CustomSectionFormatDungeon_tbl()
                        }
                    }
                };
                Config.Add("*.tbl", Dungeon_tbl);

                #endregion 副本 tbl的 [dungeon party balance]

                #region dng 的 [special passive object item]

                var dng = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[special passive object item]",
                        new List<CustomSectionFormatBase>()
                        {
                             new CustomSectionFormat_Dng_special_passive_object_item()
                        }
                    },
                     {
                        "[monster difficulty bonus]",
                        new List<CustomSectionFormatBase>()
                        {
                             new CustomSectionFormatConfig()
                             {
                                  GroupLength = new List<int>(){5}
                             }
                        }
                    },

                };
                Config.Add("*.dgn", dng);

                #endregion dng 的 [special passive object item]

                #region 技能

                var skillLevelInfo = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[level info]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatFirstLineLen()
                        }
                    },
                    {
                        "[special level up]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                 GroupLength = new List<int>(){4}
                            }
                        }
                    }
                };
                Config.Add("*.skl", skillLevelInfo);

                #endregion 技能

                #region qst 特殊项目

                var qst = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[int data]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatFirstLineSplitArray()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[use item]`"
                                    })
                                }
                            },
                            new CustomSectionFormatFirstLineSplitArray()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[disjoint item]`"
                                    }),
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "1"
                                    }),
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){2},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[use fortune coin]`"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){5},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[hunt enemy]`"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){2},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[clear map]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "0"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){1},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[clear map]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "-1"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "0"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "1"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){2},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "4"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "5"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){2},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "6"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "7"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "8"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "9"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "10"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "11"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){4},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "13"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){4},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "14"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){4},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "15"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){4},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[condition under clear]`"
                                     }),
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[sub type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "16"
                                     })
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){2},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[seeking]`"
                                     }),
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){4},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[hunt monster]`"
                                     }),
                                }
                            },
                            new CustomSectionFormatConfig
                            {
                                GroupLength=new List<int>(){3},
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData
                                     {
                                          Value = "`[custom quest]`"
                                     }),
                                }
                            }
                        }
                    },
                    {
                        "[reward selection int data]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_qst_reward__selection_int_data
                            {
                            }
                        }
                    },
                    {
                        "[reward int data]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_qst_reward__selection_int_data
                            {
                            }
                        }
                    },
                    {
                        "[enemy reward item]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig
                            {
                                GroupLength = new List<int>(){8}
                            }
                        }
                    },
                    {
                        "[dungeon info]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig
                            {
                                GroupLength = new List<int>(){2}
                            }
                        }
                    }
                };
                Config.Add("*.qst", qst);

                #endregion qst 特殊项目

                #region stk

                var stk = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[int data]",
                        new List<CustomSectionFormatBase>()
                        {
                              //设计图
                            new CustomSectionFormat_Stk_Blueprint()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[stackable type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[recipe]`0"
                                         ,Index = 0
                                    })
                                }
                            },
                            new CustomSectionFormat_Stk_Blueprint()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[stackable type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[recipe]`1"
                                         ,Index = 0
                                    })
                                }
                            },
                            //袖珍罐
                            new CustomSectionFormat_Stk_upgradable_legacy()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[stackable type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[upgradable legacy]`1"
                                         ,Index = 0
                                    })
                                }
                            },
                            //袖珍罐
                            new CustomSectionFormat_Stk_upgradable_legacy()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[stackable type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[upgradable legacy]`0"
                                         ,Index = 0
                                    })
                                }
                            }
                            ,
                            //袖珍罐
                            new CustomSectionFormat_Stk_upgradable_legacy()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[stackable type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[upgradable legacy]`2"
                                         ,Index = 0
                                    })
                                }
                            }
                        }
                    },
                    {
                        "[A condition item]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig
                            {
                                 ParentSectionName = "[upgrade limit cube info]",
                                 GroupLength = new List<int>(){2}
                            },
                        }
                    },
                    {
                        "[B condition item]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig
                            {
                                 ParentSectionName = "[upgrade limit cube info]",
                                 GroupLength = new List<int>(){2}
                            },
                        }
                    },
                    {
                        "[result item]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig
                            {
                                 ParentSectionName = "[upgrade limit cube info]",
                                 GroupLength = new List<int>(){3}
                            },
                        }
                    }
                };

                Config.Add("*.stk", stk);

                #endregion stk

                #region ETC

                var etc = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[world drop]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_Worlddrop()
                            {MaxLen = 2}
                        }
                    },
                };

                Config.Add("etc/worlddrop.etc", etc);

                //称号簿
                var bookTitle = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[title collection info]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatBookTitle()
                            {
                            }
                        }
                    },
                };
                Config.Add("etc/titlebook.etc", bookTitle);

                var normal_key = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[normal key]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatFirstLineSplitArray()
                            {
                            }
                        }
                    },
                    {
                        "[skill key]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatFirstLineSplitArray()
                            {
                            }
                        }
                    },
                    {
                        "[down key]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatFirstLineSplitArray()
                            {
                            }
                        }
                    }
                };
                Config.Add("*.rep", normal_key);
                var optiongroupselection = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[modified option selection]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){12}
                            }
                        }
                    }
                };
                Config.Add("etc/randomoption/optiongroupselection.etc", optiongroupselection);

                var chn_schedule = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[dungeon]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){17}
                            }
                        }
                    },
                    {
                        "[quest]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){17}
                            }
                        }
                    },
                    {
                        "[dungeon minimap]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){6}
                            }
                        }
                    },
                };
                Config.Add("etc/chn_schedule.etc", chn_schedule);

                var expertjob = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[expertjob level limit]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){2}
                            }
                        }
                    }
                };
                Config.Add("character/expertjob.etc", expertjob);
                //character/expertjob.etc

                #endregion ETC

                #region 装扮合成器

                var compoundavatar = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[hat avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                    {
                        "[hair avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                    {
                        "[face avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                    {
                        "[neck avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                    {
                        "[coat avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                    {
                        "[pants avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                    {
                        "[belt avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                    {
                        "[shoes avatar]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_compoundavatar()
                            {
                            }
                        }
                    },
                };

                Config.Add("etc/compoundavatar_atfighter.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_atgunner.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_atmage.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_creator_mage.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_demonic_swordman.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_fighter.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_gunner.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_mage.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_priest.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_swordman.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));
                Config.Add("etc/compoundavatar_thief.etc", new Dictionary<string, List<CustomSectionFormatBase>>(compoundavatar));

                #endregion 装扮合成器

                #region EQU

                var eqy = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[aurora graphic effects]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatFirstLineSplitArray()
                            {
                            }
                        }
                    },
                    {
                        "[avatar select ability]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_equ_avatar_select_ability()
                            {
                            }
                        }
                    }
                    ,
                    {
                        "[character item check]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){3}
                            }
                        }
                    },
                     {
                        "[int data]",
                        new List<CustomSectionFormatBase>()
                        {
                              //设计图
                            new CustomSectionFormat_Stk_Blueprint()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[stackable type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[recipe]`0"
                                         ,Index = 0
                                    })
                                }
                            },
                            new CustomSectionFormat_Stk_Blueprint()
                            {
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                    new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[stackable type]",new Models.Options.Editor.ValidationSectionData
                                    {
                                         Value = "`[recipe]`1"
                                         ,Index = 0
                                    })
                                }
                            },
                        }
                    }
                };

                Config.Add("*.equ", eqy);

                #endregion EQU

                #region 装备词典

                var customSectionFormat_Rdungeon_name = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[dungeon name]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_Rdungeon_name()
                            {
                            }
                        }
                    },
                };
                Config.Add("etc/itemdictionary/(r)dungeon_name.etc", customSectionFormat_Rdungeon_name);

                var customSectionFormat_lotterylistmakeequip = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[equipLottery list]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_lotterylistmakeequip()
                            {
                            }
                        }
                    },
                };
                Config.Add("etc/itemdictionary/(r)lotterylistmakeequip.etc", customSectionFormat_lotterylistmakeequip);

                #endregion 装备词典

                #region 魔法封印

                var customSectionFormatauctionrandomcategory = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[random category]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatauctionrandomcategory()
                            {
                            }
                        }
                    }
                };
                Config.Add("etc/randomoption/auctionrandomcategory.etc", customSectionFormatauctionrandomcategory);

                var CustomSectionFormat_regenerationrandomoption = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[regeneration price]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_regenerationrandomoption()
                            {
                            }
                        }
                    }
                };
                Config.Add("etc/randomoption/regenerationrandomoption.etc", CustomSectionFormat_regenerationrandomoption);

                var CustomSectionFormat_etcparameter_upgrade_effect = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[upgrade effect]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_etcparameter_upgrade_effect()
                            {
                            }
                        }
                    }
                };
                Config.Add("etc/etcparameter.etc", CustomSectionFormat_etcparameter_upgrade_effect);

                #endregion 魔法封印

                #region wdm

                var wdm = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[dungeon]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_wdm_dungeon()
                            {
                            }
                        }
                    }
                };
                Config.Add("*.wdm", wdm);

                #endregion wdm

                #region chr

                var chr = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[skill]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                 GroupLength = new List<int>(){2}
                            }
                        }
                    }
                };
                Config.Add("*.chr", chr);

                #endregion chr

                #region 独立掉落

                var independent_drop = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[independent drop]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_independent_drop()
                            {
                            }
                        }
                    },
                    {
                        "[list]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_independent_drop_list()
                            {
                            }
                        }
                    },
                };
                Config.Add("etc/independent_drop.etc", independent_drop);

                #endregion 独立掉落

                #region 商城

                var newcashshop = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[item]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_etc_shp(2,new List<string>{"stackable","equipment"},9,7)
                        }
                    },
                    {
                        "[premium]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_etc_shp(2,new List<string>{"stackable","equipment"},9,7)
                        }
                    },
                    {
                        "[package]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_etc_shp(2,new List<string>{"stackable","equipment"},10,6)
                        }
                    },
                };
                Config.Add("etc/newcashshop.etc", newcashshop);

                #endregion 商城

                #region etc/premiumlist_new.etc

                var CustomSectionFormat_premiumlist_new_tream = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[term]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_premiumlist_new_tream()
                        }
                    }
                };
                Config.Add("etc/premiumlist_new.etc", CustomSectionFormat_premiumlist_new_tream);

                #endregion etc/premiumlist_new.etc

                #region Map

                var map = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[special passive object]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_Map_special_passive_object()
                        }
                    },
                    {
                        "[monster]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_map_monster()
                        }
                    }
                };
                Config.Add("*.map", map);

                #endregion Map

                #region //etc/itemdictionary/(r)recipelistmakeequip.etc

                var customSectionFormat_recipelistmakeequip = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[equipRecipe list]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormat_recipelistmakeequip()
                            {
                            }
                        }
                    },
                };
                Config.Add("etc/itemdictionary/(r)recipelistmakeequip.etc", customSectionFormat_recipelistmakeequip);

                #endregion //etc/itemdictionary/(r)recipelistmakeequip.etc

                #region APD

                var apd = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[string data]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){7} ,
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData()
                                     {
                                          Value="`skill data up`"
                                     })
                                }
                            }
                        }
                    },
                    {
                        "[int data]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){3} ,
                                ValidationSectionList = new List<KeyValuePair<string, Models.Options.Editor.ValidationSectionData>>()
                                {
                                     new KeyValuePair<string, Models.Options.Editor.ValidationSectionData>("[type]",new Models.Options.Editor.ValidationSectionData()
                                     {
                                          Value="`skill level`"
                                     })
                                }
                            },
                        }
                    },
                };
                Config.Add("*.apd", apd);

                #endregion APD

                #region exj

                var exj = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[monstercard bind list]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){3},
                            }
                        }
                    },
                    {
                         "[enchanter extraction info]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                GroupLength = new List<int>(){2},
                            }
                        }
                    }
                };

                Config.Add("*.exj", exj);

                #endregion exj

                #region etc/chn_server_limititemusageinfo.etc

                var chn_server_limititemusageinfo = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[reset item]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                 GroupLength = new List<int>(){2}
                            }
                        }
                    },
                };
                Config.Add("etc/chn_server_limititemusageinfo.etc", customSectionFormat_recipelistmakeequip);

                #endregion etc/chn_server_limititemusageinfo.etc

                #region 怪物

                var mob = new Dictionary<string, List<CustomSectionFormatBase>>
                {
                    {
                        "[item]",
                        new List<CustomSectionFormatBase>()
                        {
                            new CustomSectionFormatConfig()
                            {
                                 GroupLength = new List<int>(){2}
                            }
                        }
                    },
                };
                Config.Add("*.mob", mob);

                #endregion 怪物

                foreach (XmlElement xmlElement in xml.SelectNodes("/root/File"))
                {
                    var file = xmlElement.GetAttribute("FileName");

                    if (!Config.ContainsKey(file))
                    {
                        var fileKey = new Dictionary<string, List<CustomSectionFormatBase>>();
                        Config.Add(file, fileKey);

                        AddSectionCnfig(fileKey, xmlElement);
                    }
                    else
                    {
                        AddSectionCnfig(Config[file], xmlElement);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("PVF文档格式化配置文件读取失败：" + ex.Message);
                if (showErrDialog)
                {
                    logger.ShowMsg("PVF文档格式化配置文件读取失败：" + ex.Message, true);
                }
                return false;
            }
            return true;
        }

        public static void StartHotReload()
        {
            if (_hotReloadWatcher != null)
            {
                _hotReloadWatcher.Start();
                return;
            }

            _hotReloadWatcher = new ConfigFileHotReloadWatcher(
                ConfigFilePath,
                () => Init(false),
                ex => AppSetting.Instance.GetIlogger()?.Error("脚本文件解析器配置热重载失败：" + ex.Message));
            _hotReloadWatcher.Start();
        }

        /// <summary>
        /// 初始化没有标签的 数据格式化
        /// </summary>
        private static void InitNotSectionFormatConfig()
        {
            NotSectionFormatConfig = new();

            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("*.tbl", new CustomNotSectionFormat_tbl("dungeon")));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("etc/itemgroupname.tbl", new CustomNotSectionFormat_itemgroupname_tbl(null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/bossmonsterbaseparameter.tbl", new CustomNotSectionFormatConfig(24, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/newmonsters/advanceatlar/table/advancealtarmonsterbaseparameter.tbl", new CustomNotSectionFormatConfig(24, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/chaosmonsterbaseparameter.tbl", new CustomNotSectionFormatConfig(11, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/commonmonsterbaseparameter.tbl", new CustomNotSectionFormatConfig(24, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/namedmonsterbaseparameter.tbl", new CustomNotSectionFormatConfig(24, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/summonmonsterbaseparameter.tbl", new CustomNotSectionFormatConfig(24, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("*.tbl", new CustomNotSectionFormatConfig(5, "monster")));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/monsterbaseparameter.tbl", new CustomNotSectionFormatConfig(11, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("monster/warroommonsterbaseparameter.tbl", new CustomNotSectionFormatConfig(12, null)));

            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("etc/iteminfo.dat", new CustomNotSectionFormatConfig(17, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("etc/motionhackcheck.etc", new CustomNotSectionFormatConfig(2, null)));
            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("etc/itemdictionary/(r)itemdictionary.etc", new CustomNotSectionFormat_itemdictionary(null)));

            NotSectionFormatConfig.Add(new KeyValuePair<string, CustomNotSectionFormatBase>("equipment/oldequipmentstatinfolist.dat", new CustomNotSectionFormatConfig(34, null)));
        }

        /// <summary>
        /// 获取没有标签的 格式化方法
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        internal static CustomNotSectionFormatBase? GetNotSectionFormatConfig(string fileName, string rootPath)
        {
            return GetNotSectionFormatConfig(fileName, rootPath, null);
        }

        internal static CustomNotSectionFormatBase? GetNotSectionFormatConfig(string fileName, string rootPath, ScriptParserConfigSnapshot? snapshot)
        {
            var source = snapshot?.NotSectionFormatConfig ?? NotSectionFormatConfig;
            if (source == null) return null;
            KeyValuePair<string, CustomNotSectionFormatBase>? val = source.Find(it => it.Key == fileName);
            if (val != null && val.Value.Key != null)
            {
                return (CustomNotSectionFormatBase)val.Value.Value.Clone();
            }

            foreach (var item in source)
            {
                if (!LikeOperator.LikeString(fileName, item.Key, CompareMethod.Binary)) continue;
                if (item.Value.RootPath != null && item.Value.RootPath != rootPath)
                {
                    continue;
                }
                return (CustomNotSectionFormatBase)item.Value.Clone();
            }

            return null;
        }

        private static void AddSectionCnfig(Dictionary<string, List<CustomSectionFormatBase>> dic, XmlElement xml)
        {
            if (xml.ChildNodes == null)
            {
                return;
            }
            foreach (XmlElement x2 in xml.ChildNodes)
            {
                var sectionName = x2.GetAttribute("SectionName");
                if (!dic.TryGetValue(sectionName, out var list))
                {
                    list = new List<CustomSectionFormatBase>();
                    dic.Add(sectionName, list);
                }
                string? parentSectionName = x2.GetAttribute("ParentSectionName");
                if (string.IsNullOrEmpty(parentSectionName))
                {
                    parentSectionName = null;
                }
                list.Add(new CustomSectionFormatConfig
                {
                    Description = x2.GetAttribute("SectionName"),
                    GroupLength = GetGroupLightList(x2),
                    ParentSectionName = parentSectionName
                });
            }
        }

        private static List<int> GetGroupLightList(XmlElement x2)
        {
            var groups = x2.SelectNodes("GroupLength");
            if (groups == null || groups.Count == 0)
            {
                string len = x2.GetAttribute("GroupLength");
                if (!int.TryParse(len, out int val))
                {
                    Logger?.Error("脚本文件解析器配置错误：填写不正确的GroupLength");
                    return new List<int>();
                }
                return new List<int>() { val };
            }
            else
            {
                List<int> re = new List<int>();
                foreach (XmlElement item in groups)
                {
                    if (int.TryParse(item.GetAttribute("Value"), out int val))
                    {
                        re.Add(val);
                    }
                    else
                    {
                        Logger?.Error("脚本文件解析器配置错误：填写不正确的GroupLength");
                    }
                }
                return re;
            }
        }

        public static Dictionary<string, List<CustomSectionFormatBase>> GetDic(string fileName)
        {
            return GetDic(fileName, null);
        }

        public static Dictionary<string, List<CustomSectionFormatBase>> GetDic(string fileName, ScriptParserConfigSnapshot? snapshot)
        {
            var source = snapshot?.Config ?? Config;
            if (source == null) return new();
            if (source.TryGetValue(fileName, out var val))
            {
                return val;
            }
            string dir = System.IO.Path.GetDirectoryName(fileName).Replace("\\", "/");
            if (dir == "etc/independentdrop")
            {
                if (source.TryGetValue(dir, out val))
                {
                    return val;
                }
                else
                {
                    return new Dictionary<string, List<CustomSectionFormatBase>>();
                }
            }
            // -------- 第一轮：先匹配精准规则（不包含 *） --------
            foreach (var item in source)
            {
                if (!item.Key.Contains("*") &&
                    LikeOperator.LikeString(fileName, item.Key, CompareMethod.Binary))
                {
                    return item.Value;
                }
            }

            // -------- 第二轮：再匹配通配符规则（包含 *） --------
            foreach (var item in source)
            {
                if (item.Key.Contains("*") &&
                    LikeOperator.LikeString(fileName, item.Key, CompareMethod.Binary))
                {
                    return item.Value;
                }
            }
            //foreach (var item in Config)
            //{
            //    if (LikeOperator.LikeString(fileName, item.Key, CompareMethod.Binary))
            //    {
            //        return item.Value;
            //    }
            //    //if (!LikeOperator.LikeString(fileName, item.Key, CompareMethod.Binary)) continue;
            //}

            return new();
        }

        /// <summary>
        /// 创建当前脚本解析配置快照，已打开文档使用快照避免热重载影响现有内容。
        /// </summary>
        public static ScriptParserConfigSnapshot CreateSnapshot()
        {
            return new ScriptParserConfigSnapshot(CloneConfig(Config), CloneNotSectionFormatConfig(NotSectionFormatConfig));
        }

        private static Dictionary<string, Dictionary<string, List<CustomSectionFormatBase>>> CloneConfig(
            Dictionary<string, Dictionary<string, List<CustomSectionFormatBase>>>? source)
        {
            var result = new Dictionary<string, Dictionary<string, List<CustomSectionFormatBase>>>();
            if (source == null)
            {
                return result;
            }

            foreach (var fileConfig in source)
            {
                var sectionConfig = new Dictionary<string, List<CustomSectionFormatBase>>();
                if (fileConfig.Value != null)
                {
                    foreach (var section in fileConfig.Value)
                    {
                        sectionConfig[section.Key] = section.Value == null
                            ? new List<CustomSectionFormatBase>()
                            : section.Value.Select(it => (CustomSectionFormatBase)it.Clone()).ToList();
                    }
                }
                result[fileConfig.Key] = sectionConfig;
            }

            return result;
        }

        private static List<KeyValuePair<string, CustomNotSectionFormatBase>> CloneNotSectionFormatConfig(
            List<KeyValuePair<string, CustomNotSectionFormatBase>>? source)
        {
            if (source == null)
            {
                return new();
            }

            return source
                .Select(item => new KeyValuePair<string, CustomNotSectionFormatBase>(
                    item.Key,
                    (CustomNotSectionFormatBase)item.Value.Clone()))
                .ToList();
        }

        public static CustomSectionFormatBase GetConfig(Dictionary<string, List<CustomSectionFormatBase>> dic, PvfFile file, PvfGroup pvf, string sectionName, string? parentSectionName)
        {
            if (dic == null || sectionName.IsEmpty()) return new CustomSectionFormatDefault();

            if (dic.TryGetValue(sectionName, out List<CustomSectionFormatBase>? configs))
            {
                if (configs.Count == 1)
                {
                    var config = configs[0];

                    if (config.CheckParentSectionName(parentSectionName) && config.ValidationSection(file, pvf))
                    {
                        return (CustomSectionFormatBase)config.Clone();
                    }
                }

                //优先满足要验证父节点的
                foreach (var config in configs.FindAll(it => !string.IsNullOrEmpty(it.ParentSectionName)))
                {
                    if (config.CheckParentSectionName(parentSectionName) && config.ValidationSection(file, pvf))
                    {
                        return (CustomSectionFormatBase)config.Clone();
                    }
                }
                foreach (var config in configs.FindAll(it => string.IsNullOrEmpty(it.ParentSectionName)))
                {
                    if (config.CheckParentSectionName(parentSectionName) && config.ValidationSection(file, pvf))
                    {
                        return (CustomSectionFormatBase)config.Clone();
                    }
                }
            }
            return new CustomSectionFormatDefault();
        }
    }
}
