using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020003AC RID: 940
	public static class StyleDebug
	{
		// Token: 0x06003111 RID: 12561 RVA: 0x00003789 File Offset: 0x00001989
		public static Il2CppStringArray GetStylePropertyNames()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x00003789 File Offset: 0x00001989
		public static Il2CppStringArray GetLonghandPropertyNames(string shorthandName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x00003789 File Offset: 0x00001989
		public static UnityEngine.UIElements.StyleSheets.StylePropertyId GetStylePropertyIdFromName(string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x00003789 File Offset: 0x00001989
		public static Object GetComputedStyleValue([In] ref ComputedStyle computedStyle, string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x00003789 File Offset: 0x00001989
		public static Object GetInlineStyleValue(IStyle style, string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x00003789 File Offset: 0x00001989
		public static void SetInlineStyleValue(IStyle style, string name, Object value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x00003789 File Offset: 0x00001989
		public static Type GetInlineStyleType(string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x00003789 File Offset: 0x00001989
		public static Type GetComputedStyleType(string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x00003789 File Offset: 0x00001989
		public static void FindSpecifiedStyles([In] ref ComputedStyle computedStyle, IEnumerable<UnityEngine.UIElements.StyleSheets.SelectorMatchRecord> matchRecords, Dictionary<UnityEngine.UIElements.StyleSheets.StylePropertyId, int> result)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x000E4F0C File Offset: 0x000E310C
		public static Object GetComputedStyleValue([In] ref ComputedStyle computedStyle, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			if (id <= UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOverflowPosition)
			{
				switch (id)
				{
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Color:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.color;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.FontSize:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.fontSize;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.LetterSpacing:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.letterSpacing;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.TextShadow:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.textShadow;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFont:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.unityFont;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontDefinition:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.unityFontDefinition;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontStyleAndWeight:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.unityFontStyleAndWeight;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityParagraphSpacing:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.unityParagraphSpacing;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextAlign:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.unityTextAlign;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineColor:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.unityTextOutlineColor;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineWidth:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.unityTextOutlineWidth;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Visibility:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.visibility;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.WhiteSpace:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.whiteSpace;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.WordSpacing:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.wordSpacing;
				}
				default:
					switch (id)
					{
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignContent:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.alignContent;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignItems:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.alignItems;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignSelf:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.alignSelf;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomWidth:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.borderBottomWidth;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderLeftWidth:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.borderLeftWidth;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRightWidth:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.borderRightWidth;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopWidth:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.borderTopWidth;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Bottom:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.bottom;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Display:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.display;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexBasis:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.flexBasis;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexDirection:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.flexDirection;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexGrow:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.flexGrow;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexShrink:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.flexShrink;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexWrap:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.flexWrap;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Height:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.height;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.JustifyContent:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.justifyContent;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Left:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.left;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginBottom:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.marginBottom;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginLeft:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.marginLeft;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginRight:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.marginRight;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginTop:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.marginTop;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MaxHeight:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.maxHeight;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MaxWidth:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.maxWidth;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MinHeight:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.minHeight;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MinWidth:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.minWidth;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingBottom:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.paddingBottom;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingLeft:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.paddingLeft;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingRight:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.paddingRight;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingTop:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.paddingTop;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Position:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.position;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Right:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.right;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Top:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.top;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Width:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.width;
					}
					default:
						switch (id)
						{
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.Cursor:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.cursor;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.TextOverflow:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.textOverflow;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityBackgroundImageTintColor:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unityBackgroundImageTintColor;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityBackgroundScaleMode:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unityBackgroundScaleMode;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityOverflowClipBox:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unityOverflowClipBox;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceBottom:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unitySliceBottom;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceLeft:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unitySliceLeft;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceRight:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unitySliceRight;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceTop:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unitySliceTop;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOverflowPosition:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.unityTextOverflowPosition;
						}
						}
						break;
					}
					break;
				}
			}
			else
			{
				switch (id)
				{
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Rotate:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.rotate;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Scale:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.scale;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransformOrigin:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.transformOrigin;
				}
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Translate:
				{
					ComputedStyle computedStyle2 = computedStyle;
					return computedStyle2.translate;
				}
				default:
					switch (id)
					{
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionDelay:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.transitionDelay;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionDuration:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.transitionDuration;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionProperty:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.transitionProperty;
					}
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionTimingFunction:
					{
						ComputedStyle computedStyle2 = computedStyle;
						return computedStyle2.transitionTimingFunction;
					}
					default:
						switch (id)
						{
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundColor:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.backgroundColor;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundImage:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.backgroundImage;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomColor:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderBottomColor;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomLeftRadius:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderBottomLeftRadius;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomRightRadius:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderBottomRightRadius;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderLeftColor:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderLeftColor;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRightColor:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderRightColor;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopColor:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderTopColor;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopLeftRadius:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderTopLeftRadius;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopRightRadius:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.borderTopRightRadius;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.Opacity:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.opacity;
						}
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.Overflow:
						{
							ComputedStyle computedStyle2 = computedStyle;
							return computedStyle2.overflow;
						}
						}
						break;
					}
					break;
				}
			}
			Debug.LogAssertion(string.Format("Cannot get computed style value for property id {0}", id));
			return null;
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x000E5830 File Offset: 0x000E3A30
		public static Type GetComputedStyleType(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			if (id <= UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOverflowPosition)
			{
				switch (id)
				{
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Color:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.FontSize:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.LetterSpacing:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.TextShadow:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TextShadow>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFont:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Font>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontDefinition:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<FontDefinition>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontStyleAndWeight:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<FontStyle>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityParagraphSpacing:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextAlign:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TextAnchor>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineColor:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineWidth:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Visibility:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Visibility>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.WhiteSpace:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<WhiteSpace>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.WordSpacing:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
				default:
					switch (id)
					{
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignContent:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Align>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignItems:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Align>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignSelf:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Align>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomWidth:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderLeftWidth:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRightWidth:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopWidth:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Bottom:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Display:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<DisplayStyle>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexBasis:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexDirection:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<FlexDirection>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexGrow:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexShrink:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexWrap:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Wrap>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Height:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.JustifyContent:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Justify>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Left:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginBottom:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginLeft:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginRight:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginTop:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MaxHeight:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MaxWidth:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MinHeight:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.MinWidth:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingBottom:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingLeft:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingRight:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingTop:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Position:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Position>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Right:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Top:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Width:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
					default:
						switch (id)
						{
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.Cursor:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Cursor>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.TextOverflow:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TextOverflow>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityBackgroundImageTintColor:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityBackgroundScaleMode:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<ScaleMode>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityOverflowClipBox:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<OverflowClipBox>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceBottom:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<int>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceLeft:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<int>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceRight:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<int>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceTop:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<int>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOverflowPosition:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TextOverflowPosition>());
						}
						break;
					}
					break;
				}
			}
			else
			{
				switch (id)
				{
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Rotate:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Rotate>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Scale:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Scale>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransformOrigin:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TransformOrigin>());
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Translate:
					return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Translate>());
				default:
					switch (id)
					{
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionDelay:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<List<TimeValue>>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionDuration:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<List<TimeValue>>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionProperty:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<List<StylePropertyName>>());
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.TransitionTimingFunction:
						return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<List<EasingFunction>>());
					default:
						switch (id)
						{
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundColor:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundImage:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Background>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomColor:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomLeftRadius:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomRightRadius:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderLeftColor:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRightColor:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopColor:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Color>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopLeftRadius:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopRightRadius:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Length>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.Opacity:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.Overflow:
							return Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<OverflowInternal>());
						}
						break;
					}
					break;
				}
			}
			Debug.LogAssertion(string.Format("Cannot get computed style type for property id {0}", id));
			return null;
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x00003789 File Offset: 0x00001989
		public static Object GetInlineStyleValue(IStyle style, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x00003789 File Offset: 0x00001989
		public static void SetInlineStyleValue(IStyle style, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Object value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x00003789 File Offset: 0x00001989
		public static Object ConvertComputedToInlineStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Object value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x00003789 File Offset: 0x00001989
		public static Type GetInlineStyleType(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x000E5EB0 File Offset: 0x000E40B0
		public static Il2CppStringArray GetLonghandPropertyNames(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			Il2CppStringArray il2CppStringArray;
			switch (id)
			{
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.All:
				il2CppStringArray = new Il2CppReferenceArray<string>(0L);
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderColor:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(4L);
				il2CppReferenceArray[0] = "border-top-color";
				il2CppReferenceArray[1] = "border-right-color";
				il2CppReferenceArray[2] = "border-bottom-color";
				il2CppReferenceArray[3] = "border-left-color";
				il2CppStringArray = il2CppReferenceArray;
				break;
			}
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRadius:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray2 = new Il2CppReferenceArray<string>(4L);
				il2CppReferenceArray2[0] = "border-top-left-radius";
				il2CppReferenceArray2[1] = "border-top-right-radius";
				il2CppReferenceArray2[2] = "border-bottom-right-radius";
				il2CppReferenceArray2[3] = "border-bottom-left-radius";
				il2CppStringArray = il2CppReferenceArray2;
				break;
			}
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderWidth:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray3 = new Il2CppReferenceArray<string>(4L);
				il2CppReferenceArray3[0] = "border-top-width";
				il2CppReferenceArray3[1] = "border-right-width";
				il2CppReferenceArray3[2] = "border-bottom-width";
				il2CppReferenceArray3[3] = "border-left-width";
				il2CppStringArray = il2CppReferenceArray3;
				break;
			}
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Flex:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray4 = new Il2CppReferenceArray<string>(3L);
				il2CppReferenceArray4[0] = "flex-grow";
				il2CppReferenceArray4[1] = "flex-shrink";
				il2CppReferenceArray4[2] = "flex-basis";
				il2CppStringArray = il2CppReferenceArray4;
				break;
			}
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Margin:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray5 = new Il2CppReferenceArray<string>(4L);
				il2CppReferenceArray5[0] = "margin-top";
				il2CppReferenceArray5[1] = "margin-right";
				il2CppReferenceArray5[2] = "margin-bottom";
				il2CppReferenceArray5[3] = "margin-left";
				il2CppStringArray = il2CppReferenceArray5;
				break;
			}
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Padding:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray6 = new Il2CppReferenceArray<string>(4L);
				il2CppReferenceArray6[0] = "padding-top";
				il2CppReferenceArray6[1] = "padding-right";
				il2CppReferenceArray6[2] = "padding-bottom";
				il2CppReferenceArray6[3] = "padding-left";
				il2CppStringArray = il2CppReferenceArray6;
				break;
			}
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Transition:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray7 = new Il2CppReferenceArray<string>(4L);
				il2CppReferenceArray7[0] = "transition-delay";
				il2CppReferenceArray7[1] = "transition-duration";
				il2CppReferenceArray7[2] = "transition-property";
				il2CppReferenceArray7[3] = "transition-timing-function";
				il2CppStringArray = il2CppReferenceArray7;
				break;
			}
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutline:
			{
				Il2CppReferenceArray<string> il2CppReferenceArray8 = new Il2CppReferenceArray<string>(2L);
				il2CppReferenceArray8[0] = "-unity-text-outline-color";
				il2CppReferenceArray8[1] = "-unity-text-outline-width";
				il2CppStringArray = il2CppReferenceArray8;
				break;
			}
			default:
				Debug.LogAssertion(string.Format("Cannot get longhand property names for property id {0}", id));
				il2CppStringArray = null;
				break;
			}
			return il2CppStringArray;
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x000E6068 File Offset: 0x000E4268
		public static bool IsShorthandProperty(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			bool flag;
			switch (id)
			{
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.All:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderColor:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRadius:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderWidth:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Flex:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Margin:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Padding:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Transition:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutline:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return flag;
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x000E60D8 File Offset: 0x000E42D8
		public static bool IsInheritedProperty(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			bool flag;
			switch (id)
			{
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Color:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.FontSize:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.LetterSpacing:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.TextShadow:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFont:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontDefinition:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontStyleAndWeight:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityParagraphSpacing:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextAlign:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineColor:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineWidth:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.Visibility:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.WhiteSpace:
				flag = true;
				break;
			case UnityEngine.UIElements.StyleSheets.StylePropertyId.WordSpacing:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return flag;
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x000E6170 File Offset: 0x000E4370
		public static Il2CppStructArray<UnityEngine.UIElements.StyleSheets.StylePropertyId> GetInheritedProperties()
		{
			return new UnityEngine.UIElements.StyleSheets.StylePropertyId[]
			{
				UnityEngine.UIElements.StyleSheets.StylePropertyId.Color,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.FontSize,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.LetterSpacing,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.TextShadow,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFont,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontDefinition,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontStyleAndWeight,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityParagraphSpacing,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextAlign,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineColor,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineWidth,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.Visibility,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.WhiteSpace,
				UnityEngine.UIElements.StyleSheets.StylePropertyId.WordSpacing
			};
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x000E6200 File Offset: 0x000E4400
		public static bool IsDiscreteTypeProperty(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			if (id <= UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexWrap)
			{
				if (id <= UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignSelf)
				{
					switch (id)
					{
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFont:
						return true;
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontDefinition:
						return true;
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontStyleAndWeight:
						return true;
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityParagraphSpacing:
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineColor:
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineWidth:
						break;
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextAlign:
						return true;
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.Visibility:
						return true;
					case UnityEngine.UIElements.StyleSheets.StylePropertyId.WhiteSpace:
						return true;
					default:
						switch (id)
						{
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignContent:
							return true;
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignItems:
							return true;
						case UnityEngine.UIElements.StyleSheets.StylePropertyId.AlignSelf:
							return true;
						}
						break;
					}
				}
				else
				{
					if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.Display)
					{
						return true;
					}
					if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexDirection)
					{
						return true;
					}
					if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexWrap)
					{
						return true;
					}
				}
			}
			else if (id <= UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityOverflowClipBox)
			{
				if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.JustifyContent)
				{
					return true;
				}
				if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.Position)
				{
					return true;
				}
				switch (id)
				{
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.Cursor:
					return true;
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.TextOverflow:
					return true;
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityBackgroundScaleMode:
					return true;
				case UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityOverflowClipBox:
					return true;
				}
			}
			else
			{
				if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOverflowPosition)
				{
					return true;
				}
				if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundImage)
				{
					return true;
				}
				if (id == UnityEngine.UIElements.StyleSheets.StylePropertyId.Overflow)
				{
					return true;
				}
			}
			return false;
		}
	}
}
