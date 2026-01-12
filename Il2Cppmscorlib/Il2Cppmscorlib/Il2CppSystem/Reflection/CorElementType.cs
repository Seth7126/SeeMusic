using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000625 RID: 1573
	[OriginalName("mscorlib.dll", "System.Reflection", "CorElementType")]
	[Serializable]
	public enum CorElementType : byte
	{
		// Token: 0x04003CF7 RID: 15607
		End,
		// Token: 0x04003CF8 RID: 15608
		Void,
		// Token: 0x04003CF9 RID: 15609
		Boolean,
		// Token: 0x04003CFA RID: 15610
		Char,
		// Token: 0x04003CFB RID: 15611
		I1,
		// Token: 0x04003CFC RID: 15612
		U1,
		// Token: 0x04003CFD RID: 15613
		I2,
		// Token: 0x04003CFE RID: 15614
		U2,
		// Token: 0x04003CFF RID: 15615
		I4,
		// Token: 0x04003D00 RID: 15616
		U4,
		// Token: 0x04003D01 RID: 15617
		I8,
		// Token: 0x04003D02 RID: 15618
		U8,
		// Token: 0x04003D03 RID: 15619
		R4,
		// Token: 0x04003D04 RID: 15620
		R8,
		// Token: 0x04003D05 RID: 15621
		String,
		// Token: 0x04003D06 RID: 15622
		Ptr,
		// Token: 0x04003D07 RID: 15623
		ByRef,
		// Token: 0x04003D08 RID: 15624
		ValueType,
		// Token: 0x04003D09 RID: 15625
		Class,
		// Token: 0x04003D0A RID: 15626
		Var,
		// Token: 0x04003D0B RID: 15627
		Array,
		// Token: 0x04003D0C RID: 15628
		GenericInst,
		// Token: 0x04003D0D RID: 15629
		TypedByRef,
		// Token: 0x04003D0E RID: 15630
		I = 24,
		// Token: 0x04003D0F RID: 15631
		U,
		// Token: 0x04003D10 RID: 15632
		FnPtr = 27,
		// Token: 0x04003D11 RID: 15633
		Object,
		// Token: 0x04003D12 RID: 15634
		SzArray,
		// Token: 0x04003D13 RID: 15635
		MVar,
		// Token: 0x04003D14 RID: 15636
		CModReqd,
		// Token: 0x04003D15 RID: 15637
		CModOpt,
		// Token: 0x04003D16 RID: 15638
		Internal,
		// Token: 0x04003D17 RID: 15639
		Max,
		// Token: 0x04003D18 RID: 15640
		Modifier = 64,
		// Token: 0x04003D19 RID: 15641
		Sentinel,
		// Token: 0x04003D1A RID: 15642
		Pinned = 69,
		// Token: 0x04003D1B RID: 15643
		ELEMENT_TYPE_END = 0,
		// Token: 0x04003D1C RID: 15644
		ELEMENT_TYPE_VOID,
		// Token: 0x04003D1D RID: 15645
		ELEMENT_TYPE_BOOLEAN,
		// Token: 0x04003D1E RID: 15646
		ELEMENT_TYPE_CHAR,
		// Token: 0x04003D1F RID: 15647
		ELEMENT_TYPE_I1,
		// Token: 0x04003D20 RID: 15648
		ELEMENT_TYPE_U1,
		// Token: 0x04003D21 RID: 15649
		ELEMENT_TYPE_I2,
		// Token: 0x04003D22 RID: 15650
		ELEMENT_TYPE_U2,
		// Token: 0x04003D23 RID: 15651
		ELEMENT_TYPE_I4,
		// Token: 0x04003D24 RID: 15652
		ELEMENT_TYPE_U4,
		// Token: 0x04003D25 RID: 15653
		ELEMENT_TYPE_I8,
		// Token: 0x04003D26 RID: 15654
		ELEMENT_TYPE_U8,
		// Token: 0x04003D27 RID: 15655
		ELEMENT_TYPE_R4,
		// Token: 0x04003D28 RID: 15656
		ELEMENT_TYPE_R8,
		// Token: 0x04003D29 RID: 15657
		ELEMENT_TYPE_STRING,
		// Token: 0x04003D2A RID: 15658
		ELEMENT_TYPE_PTR,
		// Token: 0x04003D2B RID: 15659
		ELEMENT_TYPE_BYREF,
		// Token: 0x04003D2C RID: 15660
		ELEMENT_TYPE_VALUETYPE,
		// Token: 0x04003D2D RID: 15661
		ELEMENT_TYPE_CLASS,
		// Token: 0x04003D2E RID: 15662
		ELEMENT_TYPE_VAR,
		// Token: 0x04003D2F RID: 15663
		ELEMENT_TYPE_ARRAY,
		// Token: 0x04003D30 RID: 15664
		ELEMENT_TYPE_GENERICINST,
		// Token: 0x04003D31 RID: 15665
		ELEMENT_TYPE_TYPEDBYREF,
		// Token: 0x04003D32 RID: 15666
		ELEMENT_TYPE_I = 24,
		// Token: 0x04003D33 RID: 15667
		ELEMENT_TYPE_U,
		// Token: 0x04003D34 RID: 15668
		ELEMENT_TYPE_FNPTR = 27,
		// Token: 0x04003D35 RID: 15669
		ELEMENT_TYPE_OBJECT,
		// Token: 0x04003D36 RID: 15670
		ELEMENT_TYPE_SZARRAY,
		// Token: 0x04003D37 RID: 15671
		ELEMENT_TYPE_MVAR,
		// Token: 0x04003D38 RID: 15672
		ELEMENT_TYPE_CMOD_REQD,
		// Token: 0x04003D39 RID: 15673
		ELEMENT_TYPE_CMOD_OPT,
		// Token: 0x04003D3A RID: 15674
		ELEMENT_TYPE_INTERNAL,
		// Token: 0x04003D3B RID: 15675
		ELEMENT_TYPE_MAX,
		// Token: 0x04003D3C RID: 15676
		ELEMENT_TYPE_MODIFIER = 64,
		// Token: 0x04003D3D RID: 15677
		ELEMENT_TYPE_SENTINEL,
		// Token: 0x04003D3E RID: 15678
		ELEMENT_TYPE_PINNED = 69
	}
}
