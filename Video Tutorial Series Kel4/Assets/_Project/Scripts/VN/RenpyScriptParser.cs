using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace HouseOfSecret
{
    public class VNParseResult
    {
        public VNScript Script { get; set; }
        public List<string> Errors { get; } = new List<string>();
        public bool Success => Errors.Count == 0;
    }

    /// <summary>
    /// Pure C# parser for Ren'Py-style .vn script files.
    /// Supports: label, scene, show, hide, named dialogue, narrator, menu, if/else,
    /// jump, add_composure, unlock_clue, check_slip, end_turn, play bgm/sfx, shake camera,
    /// start_investigation, open_deduction, show_title_card, return_to_menu.
    /// </summary>
    public static class RenpyScriptParser
    {
        private struct RawLine
        {
            public int LineNumber;
            public int Indent;
            public string Content;
        }

        private static readonly Regex SayNamedRegex = new Regex(
            @"^([A-Za-z_][A-Za-z0-9_]*)\s+""((?:\\""|[^""])*)""(?:\s*#(.*))?$",
            RegexOptions.Compiled);

        private static readonly Regex SayNarratorRegex = new Regex(
            @"^""((?:\\""|[^""])*)""(?:\s*#(.*))?$",
            RegexOptions.Compiled);

        private static readonly Regex MenuOptionRegex = new Regex(
            @"^""((?:\\""|[^""])*)""(.*):(?:\s*#.*)?$",
            RegexOptions.Compiled);

        private static readonly Regex HasClueRegex = new Regex(
            @"has_clue\(\s*""([^""]+)""\s*\)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static VNParseResult Parse(string sourceText, string sourceName = "script.vn")
        {
            var result = new VNParseResult
            {
                Script = new VNScript { SourceName = sourceName }
            };

            if (string.IsNullOrWhiteSpace(sourceText))
            {
                result.Errors.Add($"{sourceName}: Script is empty.");
                return result;
            }

            var lines = TokenizeLines(sourceText);
            int index = 0;
            ParseBlock(lines, ref index, 0, result.Script.Commands, result, isTopLevel: true);

            return result;
        }

        public static VNParseResult ParseMultiple(IEnumerable<(string name, string content)> files)
        {
            var combined = new VNParseResult
            {
                Script = new VNScript { SourceName = "CombinedVNScript" }
            };

            foreach (var file in files)
            {
                var single = Parse(file.content, file.name);
                combined.Errors.AddRange(single.Errors);

                int offset = combined.Script.Commands.Count;
                combined.Script.Commands.AddRange(single.Script.Commands);
                foreach (var kvp in single.Script.Labels)
                {
                    if (combined.Script.Labels.ContainsKey(kvp.Key))
                    {
                        combined.Errors.Add($"{file.name}: Duplicate label '{kvp.Key}'.");
                    }
                    else
                    {
                        combined.Script.Labels[kvp.Key] = kvp.Value + offset;
                    }
                }
            }

            return combined;
        }

        /// <summary>
        /// Validates jump targets and optional asset/clue registries across the parsed script.
        /// </summary>
        public static List<string> Validate(
            VNScript script,
            Func<string, bool> hasCharacter = null,
            Func<string, string, bool> hasExpression = null,
            Func<string, bool> hasBackground = null,
            Func<string, bool> hasClue = null)
        {
            var errors = new List<string>();
            ValidateCommandList(script.Commands, script, hasCharacter, hasExpression, hasBackground, hasClue, errors);
            return errors;
        }

        private static void ValidateCommandList(
            List<VNCommand> commands,
            VNScript script,
            Func<string, bool> hasCharacter,
            Func<string, string, bool> hasExpression,
            Func<string, bool> hasBackground,
            Func<string, bool> hasClue,
            List<string> errors)
        {
            foreach (var cmd in commands)
            {
                switch (cmd)
                {
                    case JumpCommand jump:
                        if (!script.Labels.ContainsKey(jump.TargetLabel))
                            errors.Add($"Line {jump.LineNumber}: Jump target label '{jump.TargetLabel}' not found.");
                        break;

                    case CheckSlipCommand slip:
                        if (!string.IsNullOrEmpty(slip.JumpLabelIfUnlocked) &&
                            !script.Labels.ContainsKey(slip.JumpLabelIfUnlocked))
                            errors.Add($"Line {slip.LineNumber}: check_slip jump target '{slip.JumpLabelIfUnlocked}' not found.");
                        break;

                    case SceneCommand scene:
                        if (hasBackground != null && !hasBackground(scene.BgID))
                            errors.Add($"Line {scene.LineNumber}: Unknown background '{scene.BgID}'.");
                        break;

                    case ShowCharacterCommand show:
                        if (hasCharacter != null && !hasCharacter(show.CharacterID))
                            errors.Add($"Line {show.LineNumber}: Unknown character '{show.CharacterID}'.");
                        else if (hasExpression != null && !hasExpression(show.CharacterID, show.Expression))
                            errors.Add($"Line {show.LineNumber}: Unknown expression '{show.Expression}' for character '{show.CharacterID}'.");
                        break;

                    case HideCharacterCommand hide:
                        if (hasCharacter != null && !hasCharacter(hide.CharacterID))
                            errors.Add($"Line {hide.LineNumber}: Unknown character '{hide.CharacterID}' in hide.");
                        break;

                    case SayCommand say:
                        if (!string.IsNullOrEmpty(say.SpeakerID) &&
                            !string.Equals(say.SpeakerID, "narrator", StringComparison.OrdinalIgnoreCase) &&
                            hasCharacter != null && !hasCharacter(say.SpeakerID))
                            errors.Add($"Line {say.LineNumber}: Unknown speaker '{say.SpeakerID}'.");
                        break;

                    case UnlockClueCommand unlock:
                        if (hasClue != null && !hasClue(unlock.ClueID))
                            errors.Add($"Line {unlock.LineNumber}: Unknown clue '{unlock.ClueID}'.");
                        break;

                    case IfCommand ifCmd:
                        if (ifCmd.ConditionKind == VNConditionKind.HasClue && hasClue != null && !hasClue(ifCmd.StringArg))
                            errors.Add($"Line {ifCmd.LineNumber}: Unknown clue '{ifCmd.StringArg}' in if condition.");
                        ValidateCommandList(ifCmd.ThenBranch, script, hasCharacter, hasExpression, hasBackground, hasClue, errors);
                        ValidateCommandList(ifCmd.ElseBranch, script, hasCharacter, hasExpression, hasBackground, hasClue, errors);
                        break;

                    case MenuCommand menu:
                        if (menu.Options.Count == 0)
                            errors.Add($"Line {menu.LineNumber}: Menu has no options.");
                        foreach (var opt in menu.Options)
                        {
                            if (!string.IsNullOrEmpty(opt.RequiredClueID) && hasClue != null && !hasClue(opt.RequiredClueID))
                                errors.Add($"Line {opt.LineNumber}: Unknown required clue '{opt.RequiredClueID}' in menu option.");
                            ValidateCommandList(opt.Body, script, hasCharacter, hasExpression, hasBackground, hasClue, errors);
                        }
                        break;
                }
            }
        }

        private static List<RawLine> TokenizeLines(string text)
        {
            var result = new List<RawLine>();
            string[] split = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

            for (int i = 0; i < split.Length; i++)
            {
                string raw = split[i];
                if (string.IsNullOrWhiteSpace(raw)) continue;

                int indent = 0;
                int pos = 0;
                while (pos < raw.Length)
                {
                    if (raw[pos] == ' ') { indent++; pos++; }
                    else if (raw[pos] == '\t') { indent += 4; pos++; }
                    else break;
                }

                string content = raw.Substring(pos).TrimEnd();
                if (string.IsNullOrEmpty(content) || content.StartsWith("#"))
                    continue;

                result.Add(new RawLine
                {
                    LineNumber = i + 1,
                    Indent = indent,
                    Content = content
                });
            }

            return result;
        }

        private static void ParseBlock(
            List<RawLine> lines,
            ref int index,
            int minIndent,
            List<VNCommand> targetList,
            VNParseResult result,
            bool isTopLevel)
        {
            while (index < lines.Count)
            {
                RawLine line = lines[index];
                if (line.Indent < minIndent)
                    break;

                string text = line.Content;

                // 1. Label
                if (text.StartsWith("label ", StringComparison.OrdinalIgnoreCase) && text.EndsWith(":"))
                {
                    string labelName = StripInlineComment(text.Substring(6)).TrimEnd(':').Trim();
                    if (isTopLevel)
                    {
                        if (result.Script.Labels.ContainsKey(labelName))
                        {
                            result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: Duplicate label '{labelName}'.");
                        }
                        else
                        {
                            result.Script.Labels[labelName] = targetList.Count;
                        }
                    }
                    targetList.Add(new LabelCommand { LineNumber = line.LineNumber, LabelName = labelName });
                    index++;
                    continue;
                }

                // 2. Menu
                if (string.Equals(StripInlineComment(text).Trim(), "menu:", StringComparison.OrdinalIgnoreCase))
                {
                    var menuCmd = new MenuCommand { LineNumber = line.LineNumber };
                    int menuIndent = line.Indent;
                    index++;

                    while (index < lines.Count && lines[index].Indent > menuIndent)
                    {
                        RawLine optLine = lines[index];
                        Match m = MenuOptionRegex.Match(optLine.Content);
                        if (!m.Success)
                        {
                            result.Errors.Add($"{result.Script.SourceName} Line {optLine.LineNumber}: Invalid menu option syntax '{optLine.Content}'.");
                            index++;
                            continue;
                        }

                        var option = new VNMenuOption
                        {
                            LineNumber = optLine.LineNumber,
                            Label = Unescape(m.Groups[1].Value)
                        };

                        string modifiers = m.Groups[2].Value;
                        Match clueMatch = HasClueRegex.Match(modifiers);
                        if (clueMatch.Success)
                            option.RequiredClueID = clueMatch.Groups[1].Value.Trim();

                        if (modifiers.IndexOf("empathy=true", StringComparison.OrdinalIgnoreCase) >= 0)
                            option.IsEmpathy = true;

                        int optIndent = optLine.Indent;
                        index++;
                        ParseBlock(lines, ref index, optIndent + 1, option.Body, result, isTopLevel: false);

                        // Propagate empathy flag to ModifyComposureCommand inside option body
                        if (option.IsEmpathy)
                        {
                            foreach (var bodyCmd in option.Body)
                            {
                                if (bodyCmd is ModifyComposureCommand comp)
                                    comp.IsEmpathy = true;
                            }
                        }

                        menuCmd.Options.Add(option);
                    }

                    targetList.Add(menuCmd);
                    continue;
                }

                // 3. If / Else
                if (text.StartsWith("if ", StringComparison.OrdinalIgnoreCase) && StripInlineComment(text).TrimEnd().EndsWith(":"))
                {
                    var ifCmd = ParseIfHeader(line, result);
                    int ifIndent = line.Indent;
                    index++;

                    if (ifCmd != null)
                    {
                        ParseBlock(lines, ref index, ifIndent + 1, ifCmd.ThenBranch, result, isTopLevel: false);

                        if (index < lines.Count &&
                            lines[index].Indent == ifIndent &&
                            string.Equals(StripInlineComment(lines[index].Content).Trim(), "else:", StringComparison.OrdinalIgnoreCase))
                        {
                            index++;
                            ParseBlock(lines, ref index, ifIndent + 1, ifCmd.ElseBranch, result, isTopLevel: false);
                        }

                        targetList.Add(ifCmd);
                    }
                    continue;
                }

                // 4. Single-line commands
                VNCommand cmd = ParseSingleLine(line, result);
                if (cmd != null)
                    targetList.Add(cmd);

                index++;
            }
        }

        private static IfCommand ParseIfHeader(RawLine line, VNParseResult result)
        {
            string header = StripInlineComment(line.Content).Trim();
            string cond = header.Substring(3, header.Length - 4).Trim(); // strip "if " and trailing ":"

            if (cond.StartsWith("route", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = cond.Split(new[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2 && Enum.TryParse(parts[1].Trim(), true, out PlayerRoute route))
                {
                    return new IfCommand
                    {
                        LineNumber = line.LineNumber,
                        ConditionKind = VNConditionKind.RouteEquals,
                        RouteArg = route
                    };
                }
            }
            else if (cond.StartsWith("composure", StringComparison.OrdinalIgnoreCase))
            {
                if (cond.Contains("<="))
                {
                    string[] parts = cond.Split(new[] { "<=" }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 2 && int.TryParse(parts[1].Trim(), out int val))
                    {
                        return new IfCommand
                        {
                            LineNumber = line.LineNumber,
                            ConditionKind = VNConditionKind.ComposureAtMost,
                            IntArg = val
                        };
                    }
                }
                else if (cond.Contains(">"))
                {
                    string[] parts = cond.Split(new[] { ">" }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 2 && int.TryParse(parts[1].Trim(), out int val))
                    {
                        return new IfCommand
                        {
                            LineNumber = line.LineNumber,
                            ConditionKind = VNConditionKind.ComposureGreaterThan,
                            IntArg = val
                        };
                    }
                }
            }
            else if (HasClueRegex.IsMatch(cond))
            {
                Match m = HasClueRegex.Match(cond);
                return new IfCommand
                {
                    LineNumber = line.LineNumber,
                    ConditionKind = VNConditionKind.HasClue,
                    StringArg = m.Groups[1].Value.Trim()
                };
            }
            else if (string.Equals(cond, "slip_unlocked", StringComparison.OrdinalIgnoreCase))
            {
                return new IfCommand
                {
                    LineNumber = line.LineNumber,
                    ConditionKind = VNConditionKind.SlipUnlocked
                };
            }

            result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: Unsupported if condition '{cond}'.");
            return null;
        }

        private static VNCommand ParseSingleLine(RawLine line, VNParseResult result)
        {
            string raw = line.Content;

            // Dialogue lines first (preserve # contradiction comment!)
            Match narratorMatch = SayNarratorRegex.Match(raw);
            if (narratorMatch.Success)
            {
                string comment = narratorMatch.Groups[2].Value;
                return new SayCommand
                {
                    LineNumber = line.LineNumber,
                    SpeakerID = string.Empty,
                    Text = Unescape(narratorMatch.Groups[1].Value),
                    IsContradiction = comment.IndexOf("contradiction", StringComparison.OrdinalIgnoreCase) >= 0
                };
            }

            // Check show_title_card "..." before generic SayNamedRegex
            string clean = StripInlineComment(raw).Trim();
            if (clean.StartsWith("show_title_card", StringComparison.OrdinalIgnoreCase))
            {
                string arg = clean.Length > 15 ? clean.Substring(15).Trim().Trim('"') : "House Of Secret";
                return new GameplayEventCommand
                {
                    LineNumber = line.LineNumber,
                    EventName = "show_title_card",
                    Argument = arg
                };
            }

            Match namedMatch = SayNamedRegex.Match(raw);
            if (namedMatch.Success)
            {
                string speaker = namedMatch.Groups[1].Value;
                string comment = namedMatch.Groups[3].Value;
                return new SayCommand
                {
                    LineNumber = line.LineNumber,
                    SpeakerID = speaker,
                    Text = Unescape(namedMatch.Groups[2].Value),
                    IsContradiction = comment.IndexOf("contradiction", StringComparison.OrdinalIgnoreCase) >= 0
                };
            }

            string[] tokens = clean.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0) return null;

            string kw = tokens[0].ToLowerInvariant();
            switch (kw)
            {
                case "scene":
                    if (tokens.Length < 2)
                    {
                        result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: 'scene' requires a background ID.");
                        return null;
                    }
                    return new SceneCommand
                    {
                        LineNumber = line.LineNumber,
                        BgID = tokens[1],
                        Transition = ParseWithTransition(tokens, 2, VNTransitionType.Fade)
                    };

                case "show":
                    if (tokens.Length < 2)
                    {
                        result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: 'show' requires a character ID.");
                        return null;
                    }
                    return ParseShowCommand(line.LineNumber, tokens);

                case "hide":
                    if (tokens.Length < 2)
                    {
                        result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: 'hide' requires a character ID.");
                        return null;
                    }
                    return new HideCharacterCommand
                    {
                        LineNumber = line.LineNumber,
                        CharacterID = tokens[1],
                        Transition = ParseWithTransition(tokens, 2, VNTransitionType.Dissolve)
                    };

                case "jump":
                    if (tokens.Length < 2)
                    {
                        result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: 'jump' requires a target label.");
                        return null;
                    }
                    return new JumpCommand
                    {
                        LineNumber = line.LineNumber,
                        TargetLabel = tokens[1]
                    };

                case "add_composure":
                    if (tokens.Length < 2 || !int.TryParse(tokens[1], out int delta))
                    {
                        result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: 'add_composure' requires an integer.");
                        return null;
                    }
                    return new ModifyComposureCommand
                    {
                        LineNumber = line.LineNumber,
                        Delta = delta
                    };

                case "unlock_clue":
                    if (tokens.Length < 2)
                    {
                        result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: 'unlock_clue' requires a clue ID.");
                        return null;
                    }
                    return new UnlockClueCommand
                    {
                        LineNumber = line.LineNumber,
                        ClueID = tokens[1]
                    };

                case "check_slip":
                    string slipTarget = (tokens.Length >= 3 && tokens[1].Equals("jump", StringComparison.OrdinalIgnoreCase))
                        ? tokens[2]
                        : (tokens.Length >= 2 ? tokens[1] : string.Empty);
                    return new CheckSlipCommand
                    {
                        LineNumber = line.LineNumber,
                        JumpLabelIfUnlocked = slipTarget
                    };

                case "play":
                    if (tokens.Length < 3)
                    {
                        result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: 'play' requires 'bgm|sfx <clipID>'.");
                        return null;
                    }
                    return new PlayAudioCommand
                    {
                        LineNumber = line.LineNumber,
                        IsBgm = tokens[1].Equals("bgm", StringComparison.OrdinalIgnoreCase),
                        ClipID = tokens[2]
                    };

                case "shake":
                    return new CameraShakeCommand
                    {
                        LineNumber = line.LineNumber
                    };

                case "end_turn":
                case "start_investigation":
                case "open_deduction":
                case "return_to_menu":
                    return new GameplayEventCommand
                    {
                        LineNumber = line.LineNumber,
                        EventName = kw,
                        Argument = tokens.Length > 1 ? tokens[1] : string.Empty
                    };

                default:
                    result.Errors.Add($"{result.Script.SourceName} Line {line.LineNumber}: Unknown command '{clean}'.");
                    return null;
            }
        }

        private static ShowCharacterCommand ParseShowCommand(int lineNumber, string[] tokens)
        {
            var cmd = new ShowCharacterCommand
            {
                LineNumber = lineNumber,
                CharacterID = tokens[1],
                Expression = "neutral",
                Position = StagePosition.Center,
                HasExplicitPosition = false,
                Transition = VNTransitionType.Dissolve
            };

            int i = 2;
            if (i < tokens.Length &&
                !tokens[i].Equals("at", StringComparison.OrdinalIgnoreCase) &&
                !tokens[i].Equals("with", StringComparison.OrdinalIgnoreCase))
            {
                cmd.Expression = tokens[i];
                i++;
            }

            while (i < tokens.Length)
            {
                if (tokens[i].Equals("at", StringComparison.OrdinalIgnoreCase) && i + 1 < tokens.Length)
                {
                    cmd.Position = ParsePosition(tokens[i + 1]);
                    cmd.HasExplicitPosition = true;
                    i += 2;
                }
                else if (tokens[i].Equals("with", StringComparison.OrdinalIgnoreCase) && i + 1 < tokens.Length)
                {
                    cmd.Transition = ParseTransition(tokens[i + 1]);
                    i += 2;
                }
                else
                {
                    i++;
                }
            }

            return cmd;
        }

        private static VNTransitionType ParseWithTransition(string[] tokens, int startIndex, VNTransitionType defaultType)
        {
            for (int i = startIndex; i < tokens.Length - 1; i++)
            {
                if (tokens[i].Equals("with", StringComparison.OrdinalIgnoreCase))
                    return ParseTransition(tokens[i + 1]);
            }
            return defaultType;
        }

        private static StagePosition ParsePosition(string token)
        {
            switch (token.ToLowerInvariant())
            {
                case "left": return StagePosition.Left;
                case "right": return StagePosition.Right;
                case "far_left": return StagePosition.FarLeft;
                case "far_right": return StagePosition.FarRight;
                default: return StagePosition.Center;
            }
        }

        private static VNTransitionType ParseTransition(string token)
        {
            switch (token.ToLowerInvariant())
            {
                case "fade": return VNTransitionType.Fade;
                case "dissolve": return VNTransitionType.Dissolve;
                case "flash": return VNTransitionType.Flash;
                case "shake": return VNTransitionType.Shake;
                default: return VNTransitionType.None;
            }
        }

        private static string StripInlineComment(string line)
        {
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"' && (i == 0 || line[i - 1] != '\\'))
                    inQuotes = !inQuotes;
                else if (line[i] == '#' && !inQuotes)
                    return line.Substring(0, i);
            }
            return line;
        }

        private static string Unescape(string s)
        {
            return s.Replace("\\\"", "\"").Replace("\\n", "\n");
        }
    }
}
