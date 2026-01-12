using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000357 RID: 855
	public enum StylePropertyId
	{
		// Token: 0x0400208C RID: 8332
		Unknown,
		// Token: 0x0400208D RID: 8333
		Custom = -1,
		// Token: 0x0400208E RID: 8334
		AlignContent = 131072,
		// Token: 0x0400208F RID: 8335
		AlignItems,
		// Token: 0x04002090 RID: 8336
		AlignSelf,
		// Token: 0x04002091 RID: 8337
		All = 262144,
		// Token: 0x04002092 RID: 8338
		BackgroundColor = 458752,
		// Token: 0x04002093 RID: 8339
		BackgroundImage,
		// Token: 0x04002094 RID: 8340
		BorderBottomColor,
		// Token: 0x04002095 RID: 8341
		BorderBottomLeftRadius,
		// Token: 0x04002096 RID: 8342
		BorderBottomRightRadius,
		// Token: 0x04002097 RID: 8343
		BorderBottomWidth = 131075,
		// Token: 0x04002098 RID: 8344
		BorderColor = 262145,
		// Token: 0x04002099 RID: 8345
		BorderLeftColor = 458757,
		// Token: 0x0400209A RID: 8346
		BorderLeftWidth = 131076,
		// Token: 0x0400209B RID: 8347
		BorderRadius = 262146,
		// Token: 0x0400209C RID: 8348
		BorderRightColor = 458758,
		// Token: 0x0400209D RID: 8349
		BorderRightWidth = 131077,
		// Token: 0x0400209E RID: 8350
		BorderTopColor = 458759,
		// Token: 0x0400209F RID: 8351
		BorderTopLeftRadius,
		// Token: 0x040020A0 RID: 8352
		BorderTopRightRadius,
		// Token: 0x040020A1 RID: 8353
		BorderTopWidth = 131078,
		// Token: 0x040020A2 RID: 8354
		BorderWidth = 262147,
		// Token: 0x040020A3 RID: 8355
		Bottom = 131079,
		// Token: 0x040020A4 RID: 8356
		Color = 65536,
		// Token: 0x040020A5 RID: 8357
		Cursor = 196608,
		// Token: 0x040020A6 RID: 8358
		Display = 131080,
		// Token: 0x040020A7 RID: 8359
		Flex = 262148,
		// Token: 0x040020A8 RID: 8360
		FlexBasis = 131081,
		// Token: 0x040020A9 RID: 8361
		FlexDirection,
		// Token: 0x040020AA RID: 8362
		FlexGrow,
		// Token: 0x040020AB RID: 8363
		FlexShrink,
		// Token: 0x040020AC RID: 8364
		FlexWrap,
		// Token: 0x040020AD RID: 8365
		FontSize = 65537,
		// Token: 0x040020AE RID: 8366
		Height = 131086,
		// Token: 0x040020AF RID: 8367
		JustifyContent,
		// Token: 0x040020B0 RID: 8368
		Left,
		// Token: 0x040020B1 RID: 8369
		LetterSpacing = 65538,
		// Token: 0x040020B2 RID: 8370
		Margin = 262149,
		// Token: 0x040020B3 RID: 8371
		MarginBottom = 131089,
		// Token: 0x040020B4 RID: 8372
		MarginLeft,
		// Token: 0x040020B5 RID: 8373
		MarginRight,
		// Token: 0x040020B6 RID: 8374
		MarginTop,
		// Token: 0x040020B7 RID: 8375
		MaxHeight,
		// Token: 0x040020B8 RID: 8376
		MaxWidth,
		// Token: 0x040020B9 RID: 8377
		MinHeight,
		// Token: 0x040020BA RID: 8378
		MinWidth,
		// Token: 0x040020BB RID: 8379
		Opacity = 458762,
		// Token: 0x040020BC RID: 8380
		Overflow,
		// Token: 0x040020BD RID: 8381
		Padding = 262150,
		// Token: 0x040020BE RID: 8382
		PaddingBottom = 131097,
		// Token: 0x040020BF RID: 8383
		PaddingLeft,
		// Token: 0x040020C0 RID: 8384
		PaddingRight,
		// Token: 0x040020C1 RID: 8385
		PaddingTop,
		// Token: 0x040020C2 RID: 8386
		Position,
		// Token: 0x040020C3 RID: 8387
		Right,
		// Token: 0x040020C4 RID: 8388
		Rotate = 327680,
		// Token: 0x040020C5 RID: 8389
		Scale,
		// Token: 0x040020C6 RID: 8390
		TextOverflow = 196609,
		// Token: 0x040020C7 RID: 8391
		TextShadow = 65539,
		// Token: 0x040020C8 RID: 8392
		Top = 131103,
		// Token: 0x040020C9 RID: 8393
		TransformOrigin = 327682,
		// Token: 0x040020CA RID: 8394
		Transition = 262151,
		// Token: 0x040020CB RID: 8395
		TransitionDelay = 393216,
		// Token: 0x040020CC RID: 8396
		TransitionDuration,
		// Token: 0x040020CD RID: 8397
		TransitionProperty,
		// Token: 0x040020CE RID: 8398
		TransitionTimingFunction,
		// Token: 0x040020CF RID: 8399
		Translate = 327683,
		// Token: 0x040020D0 RID: 8400
		UnityBackgroundImageTintColor = 196610,
		// Token: 0x040020D1 RID: 8401
		UnityBackgroundScaleMode,
		// Token: 0x040020D2 RID: 8402
		UnityFont = 65540,
		// Token: 0x040020D3 RID: 8403
		UnityFontDefinition,
		// Token: 0x040020D4 RID: 8404
		UnityFontStyleAndWeight,
		// Token: 0x040020D5 RID: 8405
		UnityOverflowClipBox = 196612,
		// Token: 0x040020D6 RID: 8406
		UnityParagraphSpacing = 65543,
		// Token: 0x040020D7 RID: 8407
		UnitySliceBottom = 196613,
		// Token: 0x040020D8 RID: 8408
		UnitySliceLeft,
		// Token: 0x040020D9 RID: 8409
		UnitySliceRight,
		// Token: 0x040020DA RID: 8410
		UnitySliceTop,
		// Token: 0x040020DB RID: 8411
		UnityTextAlign = 65544,
		// Token: 0x040020DC RID: 8412
		UnityTextOutline = 262152,
		// Token: 0x040020DD RID: 8413
		UnityTextOutlineColor = 65545,
		// Token: 0x040020DE RID: 8414
		UnityTextOutlineWidth,
		// Token: 0x040020DF RID: 8415
		UnityTextOverflowPosition = 196617,
		// Token: 0x040020E0 RID: 8416
		Visibility = 65547,
		// Token: 0x040020E1 RID: 8417
		WhiteSpace,
		// Token: 0x040020E2 RID: 8418
		Width = 131104,
		// Token: 0x040020E3 RID: 8419
		WordSpacing = 65549
	}
}
