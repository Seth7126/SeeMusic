using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000DA RID: 218
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "ErrorCode")]
	public enum ErrorCode
	{
		// Token: 0x04000B05 RID: 2821
		ERR_BadBinaryOps = 19,
		// Token: 0x04000B06 RID: 2822
		ERR_BadIndexLHS = 21,
		// Token: 0x04000B07 RID: 2823
		ERR_BadIndexCount,
		// Token: 0x04000B08 RID: 2824
		ERR_BadUnaryOp,
		// Token: 0x04000B09 RID: 2825
		ERR_NoImplicitConv = 29,
		// Token: 0x04000B0A RID: 2826
		ERR_NoExplicitConv,
		// Token: 0x04000B0B RID: 2827
		ERR_ConstOutOfRange,
		// Token: 0x04000B0C RID: 2828
		ERR_AmbigBinaryOps = 34,
		// Token: 0x04000B0D RID: 2829
		ERR_AmbigUnaryOp,
		// Token: 0x04000B0E RID: 2830
		ERR_ValueCantBeNull = 37,
		// Token: 0x04000B0F RID: 2831
		ERR_NoSuchMember = 117,
		// Token: 0x04000B10 RID: 2832
		ERR_ObjectRequired = 120,
		// Token: 0x04000B11 RID: 2833
		ERR_AmbigCall,
		// Token: 0x04000B12 RID: 2834
		ERR_BadAccess,
		// Token: 0x04000B13 RID: 2835
		ERR_AssgLvalueExpected = 131,
		// Token: 0x04000B14 RID: 2836
		ERR_NoConstructors = 143,
		// Token: 0x04000B15 RID: 2837
		ERR_PropertyLacksGet = 154,
		// Token: 0x04000B16 RID: 2838
		ERR_ObjectProhibited = 176,
		// Token: 0x04000B17 RID: 2839
		ERR_AssgReadonly = 191,
		// Token: 0x04000B18 RID: 2840
		ERR_AssgReadonlyStatic = 198,
		// Token: 0x04000B19 RID: 2841
		ERR_AssgReadonlyProp = 200,
		// Token: 0x04000B1A RID: 2842
		ERR_UnsafeNeeded = 214,
		// Token: 0x04000B1B RID: 2843
		ERR_BadBoolOp = 217,
		// Token: 0x04000B1C RID: 2844
		ERR_MustHaveOpTF,
		// Token: 0x04000B1D RID: 2845
		ERR_ConstOutOfRangeChecked = 221,
		// Token: 0x04000B1E RID: 2846
		ERR_AmbigMember = 229,
		// Token: 0x04000B1F RID: 2847
		ERR_NoImplicitConvCast = 266,
		// Token: 0x04000B20 RID: 2848
		ERR_InaccessibleGetter = 271,
		// Token: 0x04000B21 RID: 2849
		ERR_InaccessibleSetter,
		// Token: 0x04000B22 RID: 2850
		ERR_BadArity = 305,
		// Token: 0x04000B23 RID: 2851
		ERR_TypeArgsNotAllowed = 307,
		// Token: 0x04000B24 RID: 2852
		ERR_HasNoTypeVars,
		// Token: 0x04000B25 RID: 2853
		ERR_NewConstraintNotSatisfied = 310,
		// Token: 0x04000B26 RID: 2854
		ERR_GenericConstraintNotSatisfiedRefType,
		// Token: 0x04000B27 RID: 2855
		ERR_GenericConstraintNotSatisfiedNullableEnum,
		// Token: 0x04000B28 RID: 2856
		ERR_GenericConstraintNotSatisfiedNullableInterface,
		// Token: 0x04000B29 RID: 2857
		ERR_GenericConstraintNotSatisfiedValType = 315,
		// Token: 0x04000B2A RID: 2858
		ERR_CantInferMethTypeArgs = 411,
		// Token: 0x04000B2B RID: 2859
		ERR_RefConstraintNotSatisfied = 452,
		// Token: 0x04000B2C RID: 2860
		ERR_ValConstraintNotSatisfied,
		// Token: 0x04000B2D RID: 2861
		ERR_AmbigUDConv = 457,
		// Token: 0x04000B2E RID: 2862
		ERR_BindToBogus = 570,
		// Token: 0x04000B2F RID: 2863
		ERR_CantCallSpecialMethod,
		// Token: 0x04000B30 RID: 2864
		ERR_ConvertToStaticClass = 716,
		// Token: 0x04000B31 RID: 2865
		ERR_IncrementLvalueExpected = 1059,
		// Token: 0x04000B32 RID: 2866
		ERR_BadArgCount = 1501,
		// Token: 0x04000B33 RID: 2867
		ERR_BadArgTypes,
		// Token: 0x04000B34 RID: 2868
		ERR_BadProtectedAccess = 1540,
		// Token: 0x04000B35 RID: 2869
		ERR_BindToBogusProp2 = 1545,
		// Token: 0x04000B36 RID: 2870
		ERR_BindToBogusProp1,
		// Token: 0x04000B37 RID: 2871
		ERR_BadDelArgCount = 1593,
		// Token: 0x04000B38 RID: 2872
		ERR_BadDelArgTypes,
		// Token: 0x04000B39 RID: 2873
		ERR_BadCtorArgCount = 1729,
		// Token: 0x04000B3A RID: 2874
		ERR_BadNamedArgument = 1739,
		// Token: 0x04000B3B RID: 2875
		ERR_DuplicateNamedArgument,
		// Token: 0x04000B3C RID: 2876
		ERR_NamedArgumentUsedInPositional = 1744,
		// Token: 0x04000B3D RID: 2877
		ERR_BadNamedArgumentForDelegateInvoke = 1746,
		// Token: 0x04000B3E RID: 2878
		ERR_NonInvocableMemberCalled = 1955,
		// Token: 0x04000B3F RID: 2879
		ERR_BadNonTrailingNamedArgument = 8323
	}
}
