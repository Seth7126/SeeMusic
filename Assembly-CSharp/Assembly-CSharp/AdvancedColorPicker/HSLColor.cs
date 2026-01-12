using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace AdvancedColorPicker
{
	// Token: 0x0200020B RID: 523
	[Serializable]
	[StructLayout(2)]
	public struct HSLColor
	{
		// Token: 0x06006021 RID: 24609 RVA: 0x0020CE28 File Offset: 0x0020B028
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_0(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006022 RID: 24610 RVA: 0x0020CE90 File Offset: 0x0020B090
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006023 RID: 24611 RVA: 0x0020CED8 File Offset: 0x0020B0D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 229429, RefRangeEnd = 229431, XrefRangeStart = 229427, XrefRangeEnd = 229429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_0(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x0020CF2C File Offset: 0x0020B12C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_1(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006025 RID: 24613 RVA: 0x0020CF94 File Offset: 0x0020B194
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 142880, RefRangeEnd = 142931, XrefRangeStart = 142880, XrefRangeEnd = 142931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSLColor(float param_1, float param_2, float param_3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x0020D000 File Offset: 0x0020B200
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_0()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006027 RID: 24615 RVA: 0x0020D044 File Offset: 0x0020B244
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_1()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_1, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x0020D088 File Offset: 0x0020B288
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_0(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x0020D0F0 File Offset: 0x0020B2F0
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_2()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_2, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600602A RID: 24618 RVA: 0x0020D134 File Offset: 0x0020B334
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 229440, RefRangeEnd = 229444, XrefRangeStart = 229431, XrefRangeEnd = 229440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSLColor(RGBColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr__ctor_Public_Void_RGBColor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600602B RID: 24619 RVA: 0x0020D17C File Offset: 0x0020B37C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_2(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600602C RID: 24620 RVA: 0x0020D1E4 File Offset: 0x0020B3E4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600602D RID: 24621 RVA: 0x0020D22C File Offset: 0x0020B42C
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_0(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600602E RID: 24622 RVA: 0x0020D280 File Offset: 0x0020B480
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 142834, RefRangeEnd = 142870, XrefRangeStart = 142834, XrefRangeEnd = 142870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSLColor(double param_1, double param_2, double param_3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600602F RID: 24623 RVA: 0x0020D2EC File Offset: 0x0020B4EC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_2(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x0020D334 File Offset: 0x0020B534
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_1(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006031 RID: 24625 RVA: 0x0020D39C File Offset: 0x0020B59C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229446, RefRangeEnd = 229447, XrefRangeStart = 229444, XrefRangeEnd = 229446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_1(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006032 RID: 24626 RVA: 0x0020D3F0 File Offset: 0x0020B5F0
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006033 RID: 24627 RVA: 0x0020D434 File Offset: 0x0020B634
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_1(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006034 RID: 24628 RVA: 0x0020D488 File Offset: 0x0020B688
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_3()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_3, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006035 RID: 24629 RVA: 0x0020D4CC File Offset: 0x0020B6CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 229447, XrefRangeEnd = 229481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006036 RID: 24630 RVA: 0x0020D508 File Offset: 0x0020B708
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_4()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_4, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006037 RID: 24631 RVA: 0x0020D54C File Offset: 0x0020B74C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_2(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006038 RID: 24632 RVA: 0x0020D5B4 File Offset: 0x0020B7B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 229482, RefRangeEnd = 229486, XrefRangeStart = 229481, XrefRangeEnd = 229482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSLColor(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr__ctor_Public_Void_HSVColor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006039 RID: 24633 RVA: 0x0020D5FC File Offset: 0x0020B7FC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600603A RID: 24634 RVA: 0x0020D644 File Offset: 0x0020B844
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_3(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600603B RID: 24635 RVA: 0x0020D6AC File Offset: 0x0020B8AC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_4(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600603C RID: 24636 RVA: 0x0020D6F4 File Offset: 0x0020B8F4
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_2(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_2, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600603D RID: 24637 RVA: 0x0020D748 File Offset: 0x0020B948
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_5()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_5, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600603E RID: 24638 RVA: 0x0020D78C File Offset: 0x0020B98C
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_3(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_3, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600603F RID: 24639 RVA: 0x0020D7E0 File Offset: 0x0020B9E0
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_0()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006040 RID: 24640 RVA: 0x0020D824 File Offset: 0x0020BA24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229488, RefRangeEnd = 229489, XrefRangeStart = 229486, XrefRangeEnd = 229488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_2(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_2, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006041 RID: 24641 RVA: 0x0020D878 File Offset: 0x0020BA78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 229489, RefRangeEnd = 229491, XrefRangeStart = 229489, XrefRangeEnd = 229489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_1()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_1, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006042 RID: 24642 RVA: 0x0020D8BC File Offset: 0x0020BABC
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_6()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_6, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006043 RID: 24643 RVA: 0x0020D900 File Offset: 0x0020BB00
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_4(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_4, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006044 RID: 24644 RVA: 0x0020D954 File Offset: 0x0020BB54
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_3(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006045 RID: 24645 RVA: 0x0020D9BC File Offset: 0x0020BBBC
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_5(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_5, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006046 RID: 24646 RVA: 0x0020DA10 File Offset: 0x0020BC10
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_7()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_7, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006047 RID: 24647 RVA: 0x0020DA54 File Offset: 0x0020BC54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229446, RefRangeEnd = 229447, XrefRangeStart = 229446, XrefRangeEnd = 229447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_3(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_3, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006048 RID: 24648 RVA: 0x0020DAA8 File Offset: 0x0020BCA8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 229493, RefRangeEnd = 229500, XrefRangeStart = 229491, XrefRangeEnd = 229493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_4(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_4, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006049 RID: 24649 RVA: 0x0020DAFC File Offset: 0x0020BCFC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_5(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600604A RID: 24650 RVA: 0x0020DB44 File Offset: 0x0020BD44
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_6(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_6, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600604B RID: 24651 RVA: 0x0020DB98 File Offset: 0x0020BD98
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_8()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_8, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600604C RID: 24652 RVA: 0x0020DBDC File Offset: 0x0020BDDC
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_4(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600604D RID: 24653 RVA: 0x0020DC44 File Offset: 0x0020BE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 229500, XrefRangeEnd = 229503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(global::Il2CppSystem.Object param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600604E RID: 24654 RVA: 0x0020DC9C File Offset: 0x0020BE9C
		[CallerCount(0)]
		public unsafe bool Equals(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HSLColor_20, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600604F RID: 24655 RVA: 0x0020DCF0 File Offset: 0x0020BEF0
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_2()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_2, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006050 RID: 24656 RVA: 0x0020DD34 File Offset: 0x0020BF34
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_5(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006051 RID: 24657 RVA: 0x0020DD9C File Offset: 0x0020BF9C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_4(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006052 RID: 24658 RVA: 0x0020DE04 File Offset: 0x0020C004
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 229503, RefRangeEnd = 229505, XrefRangeStart = 229503, XrefRangeEnd = 229503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_3()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_3, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006053 RID: 24659 RVA: 0x0020DE48 File Offset: 0x0020C048
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_6(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006054 RID: 24660 RVA: 0x0020DE90 File Offset: 0x0020C090
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_9()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_9, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006055 RID: 24661 RVA: 0x0020DED4 File Offset: 0x0020C0D4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_7(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06006056 RID: 24662 RVA: 0x0020DF1C File Offset: 0x0020C11C
		// (set) Token: 0x060060A6 RID: 24742 RVA: 0x0020F8C8 File Offset: 0x0020DAC8
		public unsafe float NormalizedH
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 142724, RefRangeEnd = 142732, XrefRangeStart = 142724, XrefRangeEnd = 142732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_get_NormalizedH_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_set_NormalizedH_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06006057 RID: 24663 RVA: 0x0020DF60 File Offset: 0x0020C160
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_5(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006058 RID: 24664 RVA: 0x0020DFC8 File Offset: 0x0020C1C8
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_7(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_7, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006059 RID: 24665 RVA: 0x0020E01C File Offset: 0x0020C21C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_10()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_10, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600605A RID: 24666 RVA: 0x0020E060 File Offset: 0x0020C260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 229505, XrefRangeEnd = 229507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_5(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_5, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600605B RID: 24667 RVA: 0x0020E0B4 File Offset: 0x0020C2B4
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_8(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_8, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600605C RID: 24668 RVA: 0x0020E108 File Offset: 0x0020C308
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_4()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_4, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600605D RID: 24669 RVA: 0x0020E14C File Offset: 0x0020C34C
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_11()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_11, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600605E RID: 24670 RVA: 0x0020E190 File Offset: 0x0020C390
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 229493, RefRangeEnd = 229500, XrefRangeStart = 229493, XrefRangeEnd = 229500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_6(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_6, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600605F RID: 24671 RVA: 0x0020E1E4 File Offset: 0x0020C3E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 229509, RefRangeEnd = 229511, XrefRangeStart = 229507, XrefRangeEnd = 229509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_7(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_7, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006060 RID: 24672 RVA: 0x0020E238 File Offset: 0x0020C438
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_9(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_9, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006061 RID: 24673 RVA: 0x0020E28C File Offset: 0x0020C48C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_8(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006062 RID: 24674 RVA: 0x0020E2D4 File Offset: 0x0020C4D4
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_10(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_10, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006063 RID: 24675 RVA: 0x0020E328 File Offset: 0x0020C528
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_12()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_12, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006064 RID: 24676 RVA: 0x0020E36C File Offset: 0x0020C56C
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_13()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_13, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006065 RID: 24677 RVA: 0x0020E3B0 File Offset: 0x0020C5B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 229513, RefRangeEnd = 229518, XrefRangeStart = 229511, XrefRangeEnd = 229513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_8(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_8, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006066 RID: 24678 RVA: 0x0020E404 File Offset: 0x0020C604
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_6(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006067 RID: 24679 RVA: 0x0020E46C File Offset: 0x0020C66C
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_7(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006068 RID: 24680 RVA: 0x0020E4D4 File Offset: 0x0020C6D4
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_8(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_8, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006069 RID: 24681 RVA: 0x0020E53C File Offset: 0x0020C73C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 229493, RefRangeEnd = 229500, XrefRangeStart = 229493, XrefRangeEnd = 229500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_9(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_9, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600606A RID: 24682 RVA: 0x0020E590 File Offset: 0x0020C790
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_9(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_9, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600606B RID: 24683 RVA: 0x0020E5F8 File Offset: 0x0020C7F8
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_14()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_14, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600606C RID: 24684 RVA: 0x0020E63C File Offset: 0x0020C83C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_6(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600606D RID: 24685 RVA: 0x0020E6A4 File Offset: 0x0020C8A4
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_11(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_11, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600606E RID: 24686 RVA: 0x0020E6F8 File Offset: 0x0020C8F8
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_10(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_10, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600606F RID: 24687 RVA: 0x0020E760 File Offset: 0x0020C960
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229518, RefRangeEnd = 229519, XrefRangeStart = 229518, XrefRangeEnd = 229518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_5()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_5, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006070 RID: 24688 RVA: 0x0020E7A4 File Offset: 0x0020C9A4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_9(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006071 RID: 24689 RVA: 0x0020E7EC File Offset: 0x0020C9EC
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_15()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_15, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006072 RID: 24690 RVA: 0x0020E830 File Offset: 0x0020CA30
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_10(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_10, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006073 RID: 24691 RVA: 0x0020E878 File Offset: 0x0020CA78
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_11(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_11, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06006074 RID: 24692 RVA: 0x0020E8E0 File Offset: 0x0020CAE0
		public unsafe float NormalizedS
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_get_NormalizedS_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006075 RID: 24693 RVA: 0x0020E924 File Offset: 0x0020CB24
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_7(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006076 RID: 24694 RVA: 0x0020E98C File Offset: 0x0020CB8C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_12(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_12, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006077 RID: 24695 RVA: 0x0020E9F4 File Offset: 0x0020CBF4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_11(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_11, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006078 RID: 24696 RVA: 0x0020EA3C File Offset: 0x0020CC3C
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_6()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_6, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006079 RID: 24697 RVA: 0x0020EA80 File Offset: 0x0020CC80
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_16()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_16, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600607A RID: 24698 RVA: 0x0020EAC4 File Offset: 0x0020CCC4
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_8(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_8, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600607B RID: 24699 RVA: 0x0020EB2C File Offset: 0x0020CD2C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_9(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_9, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600607C RID: 24700 RVA: 0x0020EB94 File Offset: 0x0020CD94
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 229513, RefRangeEnd = 229518, XrefRangeStart = 229513, XrefRangeEnd = 229518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_10(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_10, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600607D RID: 24701 RVA: 0x0020EBE8 File Offset: 0x0020CDE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 229519, XrefRangeEnd = 229521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_11(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_11, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600607E RID: 24702 RVA: 0x0020EC3C File Offset: 0x0020CE3C
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_13(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_13, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600607F RID: 24703 RVA: 0x0020ECA4 File Offset: 0x0020CEA4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_14(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_14, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006080 RID: 24704 RVA: 0x0020ED0C File Offset: 0x0020CF0C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_10(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_10, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006081 RID: 24705 RVA: 0x0020ED74 File Offset: 0x0020CF74
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_12(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_12, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006082 RID: 24706 RVA: 0x0020EDC8 File Offset: 0x0020CFC8
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_13(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_13, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006083 RID: 24707 RVA: 0x0020EE1C File Offset: 0x0020D01C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_17()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_17, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006084 RID: 24708 RVA: 0x0020EE60 File Offset: 0x0020D060
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_15(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_15, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006085 RID: 24709 RVA: 0x0020EEC8 File Offset: 0x0020D0C8
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_14(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_14, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006086 RID: 24710 RVA: 0x0020EF1C File Offset: 0x0020D11C
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_18()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_18, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006087 RID: 24711 RVA: 0x0020EF60 File Offset: 0x0020D160
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_12(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_12, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006088 RID: 24712 RVA: 0x0020EFA8 File Offset: 0x0020D1A8
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_15(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_15, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006089 RID: 24713 RVA: 0x0020EFFC File Offset: 0x0020D1FC
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_19()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_19, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600608A RID: 24714 RVA: 0x0020F040 File Offset: 0x0020D240
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_7()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_7, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x0020F084 File Offset: 0x0020D284
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 229513, RefRangeEnd = 229518, XrefRangeStart = 229513, XrefRangeEnd = 229518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_12(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_12, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600608C RID: 24716 RVA: 0x0020F0D8 File Offset: 0x0020D2D8
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_20()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_20, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600608D RID: 24717 RVA: 0x0020F11C File Offset: 0x0020D31C
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_8()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_8, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600608E RID: 24718 RVA: 0x0020F160 File Offset: 0x0020D360
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_13(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_13, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x0020F1A8 File Offset: 0x0020D3A8
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_21()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_21, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006090 RID: 24720 RVA: 0x0020F1EC File Offset: 0x0020D3EC
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_16(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_16, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006091 RID: 24721 RVA: 0x0020F254 File Offset: 0x0020D454
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_9()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_9, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x0020F298 File Offset: 0x0020D498
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_14(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_14, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006093 RID: 24723 RVA: 0x0020F2E0 File Offset: 0x0020D4E0
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_15(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_15, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006094 RID: 24724 RVA: 0x0020F328 File Offset: 0x0020D528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229521, RefRangeEnd = 229522, XrefRangeStart = 229521, XrefRangeEnd = 229521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_10()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_10, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006095 RID: 24725 RVA: 0x0020F36C File Offset: 0x0020D56C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_22()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_22, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006096 RID: 24726 RVA: 0x0020F3B0 File Offset: 0x0020D5B0
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_17(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_17, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006097 RID: 24727 RVA: 0x0020F418 File Offset: 0x0020D618
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_11(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_11, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006098 RID: 24728 RVA: 0x0020F480 File Offset: 0x0020D680
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_11()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_11, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006099 RID: 24729 RVA: 0x0020F4C4 File Offset: 0x0020D6C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229524, RefRangeEnd = 229525, XrefRangeStart = 229522, XrefRangeEnd = 229524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_13(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_13, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600609A RID: 24730 RVA: 0x0020F518 File Offset: 0x0020D718
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_12(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_12, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600609B RID: 24731 RVA: 0x0020F580 File Offset: 0x0020D780
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_16(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_16, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600609C RID: 24732 RVA: 0x0020F5D4 File Offset: 0x0020D7D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 229527, RefRangeEnd = 229531, XrefRangeStart = 229525, XrefRangeEnd = 229527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_0(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600609D RID: 24733 RVA: 0x0020F628 File Offset: 0x0020D828
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229488, RefRangeEnd = 229489, XrefRangeStart = 229488, XrefRangeEnd = 229489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_14(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_14, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600609E RID: 24734 RVA: 0x0020F67C File Offset: 0x0020D87C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_16(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_16, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600609F RID: 24735 RVA: 0x0020F6C4 File Offset: 0x0020D8C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229533, RefRangeEnd = 229534, XrefRangeStart = 229531, XrefRangeEnd = 229533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_15(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_15, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x060060A0 RID: 24736 RVA: 0x0020F718 File Offset: 0x0020D918
		public unsafe float NormalizedL
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_get_NormalizedL_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060060A1 RID: 24737 RVA: 0x0020F75C File Offset: 0x0020D95C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_17(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_17, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060060A2 RID: 24738 RVA: 0x0020F7A4 File Offset: 0x0020D9A4
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_23()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_23, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060A3 RID: 24739 RVA: 0x0020F7E8 File Offset: 0x0020D9E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 229534, RefRangeEnd = 229535, XrefRangeStart = 229534, XrefRangeEnd = 229534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_12()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_12, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060A4 RID: 24740 RVA: 0x0020F82C File Offset: 0x0020DA2C
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_17(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_17, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060060A5 RID: 24741 RVA: 0x0020F880 File Offset: 0x0020DA80
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_18(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_18, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060060A7 RID: 24743 RVA: 0x0020F910 File Offset: 0x0020DB10
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_13(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_13, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060A8 RID: 24744 RVA: 0x0020F978 File Offset: 0x0020DB78
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_19(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_19, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060060A9 RID: 24745 RVA: 0x0020F9C0 File Offset: 0x0020DBC0
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_18(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_18, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060060AA RID: 24746 RVA: 0x0020FA14 File Offset: 0x0020DC14
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_24()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Single_24, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060AB RID: 24747 RVA: 0x0020FA58 File Offset: 0x0020DC58
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_20(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_20, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060060AC RID: 24748 RVA: 0x0020FAA0 File Offset: 0x0020DCA0
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSLColor_19(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_19, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060060AD RID: 24749 RVA: 0x0020FAF4 File Offset: 0x0020DCF4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 229493, RefRangeEnd = 229500, XrefRangeStart = 229493, XrefRangeEnd = 229500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_16(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_16, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060060AE RID: 24750 RVA: 0x0020FB48 File Offset: 0x0020DD48
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_18(HSLColor param_0, HSLColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_18, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060AF RID: 24751 RVA: 0x0020FBB0 File Offset: 0x0020DDB0
		// Note: this type is marked as 'beforefieldinit'.
		static HSLColor()
		{
			Il2CppClassPointerStore<HSLColor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "HSLColor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HSLColor>.NativeClassPtr);
			HSLColor.NativeFieldInfoPtr_Flag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, "Flag");
			HSLColor.NativeFieldInfoPtr_H = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, "H");
			HSLColor.NativeFieldInfoPtr_S = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, "S");
			HSLColor.NativeFieldInfoPtr_L = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, "L");
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679337);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679338);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679339);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679340);
			HSLColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679341);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679342);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679343);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679344);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679345);
			HSLColor.NativeMethodInfoPtr__ctor_Public_Void_RGBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679346);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679347);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679348);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679349);
			HSLColor.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679350);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679351);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679352);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679353);
			HSLColor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679354);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679355);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679356);
			HSLColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679357);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679358);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679359);
			HSLColor.NativeMethodInfoPtr__ctor_Public_Void_HSVColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679360);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679361);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679362);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679363);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679364);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679365);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679366);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679367);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679368);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679369);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679370);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679371);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679372);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679373);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679374);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679375);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679376);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679377);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679378);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679379);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679380);
			HSLColor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679381);
			HSLColor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HSLColor_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679382);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679383);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679384);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679385);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679386);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679387);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679388);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679389);
			HSLColor.NativeMethodInfoPtr_get_NormalizedH_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679390);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679391);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679392);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679393);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679394);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679395);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679396);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679397);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679398);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679399);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679400);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679401);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679402);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679403);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679404);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679405);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679406);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679407);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679408);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679409);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679410);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679411);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679412);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679413);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679414);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679415);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679416);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679417);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679418);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679419);
			HSLColor.NativeMethodInfoPtr_get_NormalizedS_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679420);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679421);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679422);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679423);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679424);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679425);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679426);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679427);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679428);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679429);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679430);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679431);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679432);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679433);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679434);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679435);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679436);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679437);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679438);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679439);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679440);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679441);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679442);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679443);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679444);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679445);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679446);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679447);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679448);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679449);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679450);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679451);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679452);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679453);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679454);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679455);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679456);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679457);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679458);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679459);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679460);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679461);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679462);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679463);
			HSLColor.NativeMethodInfoPtr_get_NormalizedL_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679464);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679465);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679466);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679467);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679468);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679469);
			HSLColor.NativeMethodInfoPtr_set_NormalizedH_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679470);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679471);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679472);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679473);
			HSLColor.NativeMethodInfoPtr_Method_Public_Single_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679474);
			HSLColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679475);
			HSLColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679476);
			HSLColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679477);
			HSLColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, 100679478);
		}

		// Token: 0x060060B0 RID: 24752 RVA: 0x00210748 File Offset: 0x0020E948
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HSLColor>.NativeClassPtr, ref this));
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x060060B1 RID: 24753 RVA: 0x0021075C File Offset: 0x0020E95C
		// (set) Token: 0x060060B2 RID: 24754 RVA: 0x0021077A File Offset: 0x0020E97A
		public unsafe static EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique Flag
		{
			get
			{
				EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique enumPublicSealedvaRGHSRG10HSRGHSHSHSUnique;
				IL2CPP.il2cpp_field_static_get_value(HSLColor.NativeFieldInfoPtr_Flag, (void*)(&enumPublicSealedvaRGHSRG10HSRGHSHSHSUnique));
				return enumPublicSealedvaRGHSRG10HSRGHSHSHSUnique;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HSLColor.NativeFieldInfoPtr_Flag, (void*)(&value));
			}
		}

		// Token: 0x04004FE4 RID: 20452
		private static readonly IntPtr NativeFieldInfoPtr_Flag;

		// Token: 0x04004FE5 RID: 20453
		private static readonly IntPtr NativeFieldInfoPtr_H;

		// Token: 0x04004FE6 RID: 20454
		private static readonly IntPtr NativeFieldInfoPtr_S;

		// Token: 0x04004FE7 RID: 20455
		private static readonly IntPtr NativeFieldInfoPtr_L;

		// Token: 0x04004FE8 RID: 20456
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_0;

		// Token: 0x04004FE9 RID: 20457
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

		// Token: 0x04004FEA RID: 20458
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_0;

		// Token: 0x04004FEB RID: 20459
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_1;

		// Token: 0x04004FEC RID: 20460
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0;

		// Token: 0x04004FED RID: 20461
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_0;

		// Token: 0x04004FEE RID: 20462
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_1;

		// Token: 0x04004FEF RID: 20463
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_0;

		// Token: 0x04004FF0 RID: 20464
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_2;

		// Token: 0x04004FF1 RID: 20465
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RGBColor_0;

		// Token: 0x04004FF2 RID: 20466
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_2;

		// Token: 0x04004FF3 RID: 20467
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

		// Token: 0x04004FF4 RID: 20468
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_0;

		// Token: 0x04004FF5 RID: 20469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_0;

		// Token: 0x04004FF6 RID: 20470
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

		// Token: 0x04004FF7 RID: 20471
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_1;

		// Token: 0x04004FF8 RID: 20472
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_1;

		// Token: 0x04004FF9 RID: 20473
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04004FFA RID: 20474
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_1;

		// Token: 0x04004FFB RID: 20475
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_3;

		// Token: 0x04004FFC RID: 20476
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04004FFD RID: 20477
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_4;

		// Token: 0x04004FFE RID: 20478
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_2;

		// Token: 0x04004FFF RID: 20479
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HSVColor_0;

		// Token: 0x04005000 RID: 20480
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

		// Token: 0x04005001 RID: 20481
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_3;

		// Token: 0x04005002 RID: 20482
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4;

		// Token: 0x04005003 RID: 20483
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_2;

		// Token: 0x04005004 RID: 20484
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_5;

		// Token: 0x04005005 RID: 20485
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_3;

		// Token: 0x04005006 RID: 20486
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

		// Token: 0x04005007 RID: 20487
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_2;

		// Token: 0x04005008 RID: 20488
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

		// Token: 0x04005009 RID: 20489
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_6;

		// Token: 0x0400500A RID: 20490
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_4;

		// Token: 0x0400500B RID: 20491
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_3;

		// Token: 0x0400500C RID: 20492
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_5;

		// Token: 0x0400500D RID: 20493
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_7;

		// Token: 0x0400500E RID: 20494
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_3;

		// Token: 0x0400500F RID: 20495
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_4;

		// Token: 0x04005010 RID: 20496
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5;

		// Token: 0x04005011 RID: 20497
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_6;

		// Token: 0x04005012 RID: 20498
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_8;

		// Token: 0x04005013 RID: 20499
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_4;

		// Token: 0x04005014 RID: 20500
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04005015 RID: 20501
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HSLColor_20;

		// Token: 0x04005016 RID: 20502
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_2;

		// Token: 0x04005017 RID: 20503
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_5;

		// Token: 0x04005018 RID: 20504
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_4;

		// Token: 0x04005019 RID: 20505
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_3;

		// Token: 0x0400501A RID: 20506
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6;

		// Token: 0x0400501B RID: 20507
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_9;

		// Token: 0x0400501C RID: 20508
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7;

		// Token: 0x0400501D RID: 20509
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedH_Public_get_Single_0;

		// Token: 0x0400501E RID: 20510
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_5;

		// Token: 0x0400501F RID: 20511
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_7;

		// Token: 0x04005020 RID: 20512
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_10;

		// Token: 0x04005021 RID: 20513
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_5;

		// Token: 0x04005022 RID: 20514
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_8;

		// Token: 0x04005023 RID: 20515
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_4;

		// Token: 0x04005024 RID: 20516
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_11;

		// Token: 0x04005025 RID: 20517
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_6;

		// Token: 0x04005026 RID: 20518
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_7;

		// Token: 0x04005027 RID: 20519
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_9;

		// Token: 0x04005028 RID: 20520
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8;

		// Token: 0x04005029 RID: 20521
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_10;

		// Token: 0x0400502A RID: 20522
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_12;

		// Token: 0x0400502B RID: 20523
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_13;

		// Token: 0x0400502C RID: 20524
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_8;

		// Token: 0x0400502D RID: 20525
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_6;

		// Token: 0x0400502E RID: 20526
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_7;

		// Token: 0x0400502F RID: 20527
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_8;

		// Token: 0x04005030 RID: 20528
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_9;

		// Token: 0x04005031 RID: 20529
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_9;

		// Token: 0x04005032 RID: 20530
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_14;

		// Token: 0x04005033 RID: 20531
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_6;

		// Token: 0x04005034 RID: 20532
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_11;

		// Token: 0x04005035 RID: 20533
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_10;

		// Token: 0x04005036 RID: 20534
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_5;

		// Token: 0x04005037 RID: 20535
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9;

		// Token: 0x04005038 RID: 20536
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_15;

		// Token: 0x04005039 RID: 20537
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_10;

		// Token: 0x0400503A RID: 20538
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_11;

		// Token: 0x0400503B RID: 20539
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedS_Public_get_Single_0;

		// Token: 0x0400503C RID: 20540
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_7;

		// Token: 0x0400503D RID: 20541
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_12;

		// Token: 0x0400503E RID: 20542
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_11;

		// Token: 0x0400503F RID: 20543
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_6;

		// Token: 0x04005040 RID: 20544
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_16;

		// Token: 0x04005041 RID: 20545
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_8;

		// Token: 0x04005042 RID: 20546
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_9;

		// Token: 0x04005043 RID: 20547
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_10;

		// Token: 0x04005044 RID: 20548
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_11;

		// Token: 0x04005045 RID: 20549
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_13;

		// Token: 0x04005046 RID: 20550
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_14;

		// Token: 0x04005047 RID: 20551
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_10;

		// Token: 0x04005048 RID: 20552
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_12;

		// Token: 0x04005049 RID: 20553
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_13;

		// Token: 0x0400504A RID: 20554
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_17;

		// Token: 0x0400504B RID: 20555
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_15;

		// Token: 0x0400504C RID: 20556
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_14;

		// Token: 0x0400504D RID: 20557
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_18;

		// Token: 0x0400504E RID: 20558
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_12;

		// Token: 0x0400504F RID: 20559
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_15;

		// Token: 0x04005050 RID: 20560
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_19;

		// Token: 0x04005051 RID: 20561
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_7;

		// Token: 0x04005052 RID: 20562
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_12;

		// Token: 0x04005053 RID: 20563
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_20;

		// Token: 0x04005054 RID: 20564
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_8;

		// Token: 0x04005055 RID: 20565
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_13;

		// Token: 0x04005056 RID: 20566
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_21;

		// Token: 0x04005057 RID: 20567
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_16;

		// Token: 0x04005058 RID: 20568
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_9;

		// Token: 0x04005059 RID: 20569
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_14;

		// Token: 0x0400505A RID: 20570
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_15;

		// Token: 0x0400505B RID: 20571
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_10;

		// Token: 0x0400505C RID: 20572
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_22;

		// Token: 0x0400505D RID: 20573
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_17;

		// Token: 0x0400505E RID: 20574
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_11;

		// Token: 0x0400505F RID: 20575
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_11;

		// Token: 0x04005060 RID: 20576
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_13;

		// Token: 0x04005061 RID: 20577
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_12;

		// Token: 0x04005062 RID: 20578
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_16;

		// Token: 0x04005063 RID: 20579
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_0;

		// Token: 0x04005064 RID: 20580
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_14;

		// Token: 0x04005065 RID: 20581
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_16;

		// Token: 0x04005066 RID: 20582
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_15;

		// Token: 0x04005067 RID: 20583
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedL_Public_get_Single_0;

		// Token: 0x04005068 RID: 20584
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_17;

		// Token: 0x04005069 RID: 20585
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_23;

		// Token: 0x0400506A RID: 20586
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_12;

		// Token: 0x0400506B RID: 20587
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_17;

		// Token: 0x0400506C RID: 20588
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_18;

		// Token: 0x0400506D RID: 20589
		private static readonly IntPtr NativeMethodInfoPtr_set_NormalizedH_Public_set_Void_Single_0;

		// Token: 0x0400506E RID: 20590
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_13;

		// Token: 0x0400506F RID: 20591
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_19;

		// Token: 0x04005070 RID: 20592
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_18;

		// Token: 0x04005071 RID: 20593
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_24;

		// Token: 0x04005072 RID: 20594
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_20;

		// Token: 0x04005073 RID: 20595
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSLColor_19;

		// Token: 0x04005074 RID: 20596
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_16;

		// Token: 0x04005075 RID: 20597
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSLColor_HSLColor_PDM_18;

		// Token: 0x04005076 RID: 20598
		[FieldOffset(0)]
		public double H;

		// Token: 0x04005077 RID: 20599
		[FieldOffset(8)]
		public double S;

		// Token: 0x04005078 RID: 20600
		[FieldOffset(16)]
		public double L;
	}
}
