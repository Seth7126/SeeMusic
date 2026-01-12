using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace AdvancedColorPicker
{
	// Token: 0x02000125 RID: 293
	[Serializable]
	[StructLayout(2)]
	public struct HSVColor
	{
		// Token: 0x06003849 RID: 14409 RVA: 0x0012E6D8 File Offset: 0x0012C8D8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_0(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x0012E740 File Offset: 0x0012C940
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 142671, RefRangeEnd = 142679, XrefRangeStart = 142669, XrefRangeEnd = 142671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_0(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x0012E794 File Offset: 0x0012C994
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_0()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x0012E7D8 File Offset: 0x0012C9D8
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_0(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x0012E840 File Offset: 0x0012CA40
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_1(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x0600384E RID: 14414 RVA: 0x0012E8A8 File Offset: 0x0012CAA8
		// (set) Token: 0x06003869 RID: 14441 RVA: 0x0012F108 File Offset: 0x0012D308
		public unsafe float NormalizedH
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 142724, RefRangeEnd = 142732, XrefRangeStart = 142724, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_get_NormalizedH_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_set_NormalizedH_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x0012E8EC File Offset: 0x0012CAEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142732, XrefRangeEnd = 142734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_0(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x0012E940 File Offset: 0x0012CB40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142736, RefRangeEnd = 142737, XrefRangeStart = 142734, XrefRangeEnd = 142736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_1(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x0012E994 File Offset: 0x0012CB94
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_0(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x0012E9DC File Offset: 0x0012CBDC
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_1(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x0012EA44 File Offset: 0x0012CC44
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_0(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x0012EA98 File Offset: 0x0012CC98
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_2(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x0012EB00 File Offset: 0x0012CD00
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_1()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_1, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x0012EB44 File Offset: 0x0012CD44
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_1(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x0012EB8C File Offset: 0x0012CD8C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_2()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_2, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x0012EBD0 File Offset: 0x0012CDD0
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x0012EC18 File Offset: 0x0012CE18
		[CallerCount(0)]
		public unsafe bool Equals(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HSVColor_16, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x0012EC6C File Offset: 0x0012CE6C
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_1(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x0012ECC0 File Offset: 0x0012CEC0
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x0012ED08 File Offset: 0x0012CF08
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_3()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_3, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x0012ED4C File Offset: 0x0012CF4C
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_0()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x0012ED90 File Offset: 0x0012CF90
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_2(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_2, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x0012EDE4 File Offset: 0x0012CFE4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_2(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_2, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x0012EE2C File Offset: 0x0012D02C
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_1()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_1, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x0012EE70 File Offset: 0x0012D070
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_3(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x0012EED8 File Offset: 0x0012D0D8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_2(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x0012EF40 File Offset: 0x0012D140
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_3(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_3, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x0012EF94 File Offset: 0x0012D194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142757, XrefRangeEnd = 142760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(global::Il2CppSystem.Object param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x0012EFEC File Offset: 0x0012D1EC
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_4()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_4, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x0012F030 File Offset: 0x0012D230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142762, RefRangeEnd = 142763, XrefRangeStart = 142760, XrefRangeEnd = 142762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_2(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_2, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060038A5 RID: 14501 RVA: 0x001303DC File Offset: 0x0012E5DC
		// (set) Token: 0x06003867 RID: 14439 RVA: 0x0012F084 File Offset: 0x0012D284
		public unsafe float NormalizedS
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_get_NormalizedS_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_set_NormalizedS_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x0012F0CC File Offset: 0x0012D2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142763, XrefRangeEnd = 142797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x0012F150 File Offset: 0x0012D350
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_4(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_4, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x0012F1A4 File Offset: 0x0012D3A4
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_4(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x0012F20C File Offset: 0x0012D40C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_5()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_5, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x0012F250 File Offset: 0x0012D450
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_5(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x0012F2B8 File Offset: 0x0012D4B8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_3(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x0012F320 File Offset: 0x0012D520
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_2(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x0012F368 File Offset: 0x0012D568
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_6(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x0012F3D0 File Offset: 0x0012D5D0
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x0012F418 File Offset: 0x0012D618
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_3(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_3, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x0012F460 File Offset: 0x0012D660
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_4(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_4, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x0012F4A8 File Offset: 0x0012D6A8
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_2()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_2, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x0012F4EC File Offset: 0x0012D6EC
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_3()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_3, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x0012F530 File Offset: 0x0012D730
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_5(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_5, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x0012F578 File Offset: 0x0012D778
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 142807, RefRangeEnd = 142811, XrefRangeStart = 142797, XrefRangeEnd = 142807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSVColor(RGBColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr__ctor_Public_Void_RGBColor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x0012F5C0 File Offset: 0x0012D7C0
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_6()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_6, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x0012F604 File Offset: 0x0012D804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142762, RefRangeEnd = 142763, XrefRangeStart = 142762, XrefRangeEnd = 142763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_3(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_3, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x0012F658 File Offset: 0x0012D858
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_4(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x0012F6C0 File Offset: 0x0012D8C0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_7()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_7, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x0012F704 File Offset: 0x0012D904
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_5(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_5, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x0012F758 File Offset: 0x0012D958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142811, RefRangeEnd = 142812, XrefRangeStart = 142811, XrefRangeEnd = 142811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_4()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_4, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x0012F79C File Offset: 0x0012D99C
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_6(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_6, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x0012F7F0 File Offset: 0x0012D9F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142814, RefRangeEnd = 142815, XrefRangeStart = 142812, XrefRangeEnd = 142814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_4(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_4, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x0012F844 File Offset: 0x0012DA44
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_7(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_7, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x0012F898 File Offset: 0x0012DA98
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_6(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_6, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x0012F8E0 File Offset: 0x0012DAE0
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_8(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_8, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x0012F934 File Offset: 0x0012DB34
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_7(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_7, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003884 RID: 14468 RVA: 0x0012F97C File Offset: 0x0012DB7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142815, RefRangeEnd = 142816, XrefRangeStart = 142815, XrefRangeEnd = 142815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_5()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_5, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x0012F9C0 File Offset: 0x0012DBC0
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_6()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_6, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x0012FA04 File Offset: 0x0012DC04
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_7(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x0012FA6C File Offset: 0x0012DC6C
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_8(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_8, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x0012FAD4 File Offset: 0x0012DCD4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_8()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_8, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x0012FB18 File Offset: 0x0012DD18
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_5(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x0012FB80 File Offset: 0x0012DD80
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_9()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_9, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x0012FBC4 File Offset: 0x0012DDC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142818, RefRangeEnd = 142820, XrefRangeStart = 142816, XrefRangeEnd = 142818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_5(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_5, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x0012FC18 File Offset: 0x0012DE18
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_9(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_9, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x0012FC80 File Offset: 0x0012DE80
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_8(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_8, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600388E RID: 14478 RVA: 0x0012FCC8 File Offset: 0x0012DEC8
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_4(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x0012FD10 File Offset: 0x0012DF10
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_10()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_10, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x0012FD54 File Offset: 0x0012DF54
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_9(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_9, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x0012FDA8 File Offset: 0x0012DFA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142822, RefRangeEnd = 142823, XrefRangeStart = 142820, XrefRangeEnd = 142822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_6(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_6, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x0012FDFC File Offset: 0x0012DFFC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_9(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_9, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x0012FE44 File Offset: 0x0012E044
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_10(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_10, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x0012FEAC File Offset: 0x0012E0AC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_10(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_10, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x0012FEF4 File Offset: 0x0012E0F4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_11(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_11, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x0012FF5C File Offset: 0x0012E15C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142823, RefRangeEnd = 142825, XrefRangeStart = 142823, XrefRangeEnd = 142823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_7()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_7, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x0012FFA0 File Offset: 0x0012E1A0
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_8()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_8, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x0012FFE4 File Offset: 0x0012E1E4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_11(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_11, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x00130CC4 File Offset: 0x0012EEC4
		// (set) Token: 0x06003899 RID: 14489 RVA: 0x0013002C File Offset: 0x0012E22C
		public unsafe float NormalizedV
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_get_NormalizedV_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_set_NormalizedV_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x00130074 File Offset: 0x0012E274
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_10(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_10, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x001300C8 File Offset: 0x0012E2C8
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_11(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_11, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x0013011C File Offset: 0x0012E31C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_11()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_11, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00130160 File Offset: 0x0012E360
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_12(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_12, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x001301A8 File Offset: 0x0012E3A8
		[CallerCount(0)]
		public unsafe float Method_Public_Single_PDM_9()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_9, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x001301EC File Offset: 0x0012E3EC
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_12()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_12, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x00130230 File Offset: 0x0012E430
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_13()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_13, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x00130274 File Offset: 0x0012E474
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_12(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_12, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x001302DC File Offset: 0x0012E4DC
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_13(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_13, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x00130344 File Offset: 0x0012E544
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_12(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_12, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x00130398 File Offset: 0x0012E598
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_14()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_14, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x00130420 File Offset: 0x0012E620
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_15()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_15, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x00130464 File Offset: 0x0012E664
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_13(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_13, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x001304AC File Offset: 0x0012E6AC
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_14(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_14, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x00130514 File Offset: 0x0012E714
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_5(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x0013055C File Offset: 0x0012E75C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_6(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x001305A4 File Offset: 0x0012E7A4
		[CallerCount(0)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_15(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_15, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x0013060C File Offset: 0x0012E80C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_14(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_14, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x00130654 File Offset: 0x0012E854
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 142827, RefRangeEnd = 142831, XrefRangeStart = 142825, XrefRangeEnd = 142827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_7(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_7, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x001306A8 File Offset: 0x0012E8A8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_6(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x00130710 File Offset: 0x0012E910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142822, RefRangeEnd = 142823, XrefRangeStart = 142822, XrefRangeEnd = 142823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_8(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_8, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x00130764 File Offset: 0x0012E964
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_15(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_15, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x001307AC File Offset: 0x0012E9AC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_16(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_16, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x001307F4 File Offset: 0x0012E9F4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_17(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_17, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x0013083C File Offset: 0x0012EA3C
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x00130880 File Offset: 0x0012EA80
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_7(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x001308E8 File Offset: 0x0012EAE8
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_18(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_18, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x00130930 File Offset: 0x0012EB30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142832, RefRangeEnd = 142834, XrefRangeStart = 142831, XrefRangeEnd = 142832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSVColor(HSLColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr__ctor_Public_Void_HSLColor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x00130978 File Offset: 0x0012EB78
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_19(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_19, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x001309C0 File Offset: 0x0012EBC0
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_8(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_8, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x00130A28 File Offset: 0x0012EC28
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_7(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x00130A70 File Offset: 0x0012EC70
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_20(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_20, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x00130AB8 File Offset: 0x0012ECB8
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 142834, RefRangeEnd = 142870, XrefRangeStart = 142834, XrefRangeEnd = 142834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSVColor(double param_1, double param_2, double param_3)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x00130B24 File Offset: 0x0012ED24
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_21(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_21, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x00130B6C File Offset: 0x0012ED6C
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_13(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_13, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x00130BC0 File Offset: 0x0012EDC0
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_22(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_22, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x00130C08 File Offset: 0x0012EE08
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_9(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_9, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x00130C70 File Offset: 0x0012EE70
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 142827, RefRangeEnd = 142831, XrefRangeStart = 142827, XrefRangeEnd = 142831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_9(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_9, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x00130D08 File Offset: 0x0012EF08
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_14(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_14, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x00130D5C File Offset: 0x0012EF5C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_8(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x00130DA4 File Offset: 0x0012EFA4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_16()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_16, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x00130DE8 File Offset: 0x0012EFE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142872, RefRangeEnd = 142873, XrefRangeStart = 142870, XrefRangeEnd = 142872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_10(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_10, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x00130E3C File Offset: 0x0012F03C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_10(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_10, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x00130EA4 File Offset: 0x0012F0A4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_17()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_17, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x00130EE8 File Offset: 0x0012F0E8
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_18()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_18, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x00130F2C File Offset: 0x0012F12C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_16(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_16, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x00130F94 File Offset: 0x0012F194
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_23(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_23, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x00130FDC File Offset: 0x0012F1DC
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_11(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_11, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x00131044 File Offset: 0x0012F244
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_19()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_19, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x00131088 File Offset: 0x0012F288
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_20()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_20, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x001310CC File Offset: 0x0012F2CC
		[CallerCount(0)]
		public unsafe bool Method_Public_Virtual_Final_New_Boolean_HSVColor_15(HSVColor param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_15, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x00131120 File Offset: 0x0012F320
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_24(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_24, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x00131168 File Offset: 0x0012F368
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_21()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_21, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x001311AC File Offset: 0x0012F3AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 142827, RefRangeEnd = 142831, XrefRangeStart = 142827, XrefRangeEnd = 142831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_11(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_11, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x00131200 File Offset: 0x0012F400
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_22()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_22, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x00131244 File Offset: 0x0012F444
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_25(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_25, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x0013128C File Offset: 0x0012F48C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142875, RefRangeEnd = 142876, XrefRangeStart = 142873, XrefRangeEnd = 142875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_12(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_12, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x001312E0 File Offset: 0x0012F4E0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 142671, RefRangeEnd = 142679, XrefRangeStart = 142671, XrefRangeEnd = 142679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_1(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_1, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x00131334 File Offset: 0x0012F534
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_17(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_17, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x0013139C File Offset: 0x0012F59C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_26(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_26, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x001313E4 File Offset: 0x0012F5E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142814, RefRangeEnd = 142815, XrefRangeStart = 142814, XrefRangeEnd = 142815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_13(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_13, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x00131438 File Offset: 0x0012F638
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 142737, RefRangeEnd = 142757, XrefRangeStart = 142737, XrefRangeEnd = 142757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_23()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_23, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x0013147C File Offset: 0x0012F67C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_27(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_27, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x001314C4 File Offset: 0x0012F6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142876, XrefRangeEnd = 142878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Public_Color32_Byte_PDM_14(byte param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_14, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x00131518 File Offset: 0x0012F718
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_24()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_24, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x0013155C File Offset: 0x0012F75C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_28(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_28, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x001315A4 File Offset: 0x0012F7A4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 142701, RefRangeEnd = 142724, XrefRangeStart = 142701, XrefRangeEnd = 142724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_18(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_18, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x0013160C File Offset: 0x0012F80C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142878, RefRangeEnd = 142880, XrefRangeStart = 142878, XrefRangeEnd = 142878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_10()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_10, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x00131650 File Offset: 0x0012F850
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 142880, RefRangeEnd = 142931, XrefRangeStart = 142880, XrefRangeEnd = 142880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HSVColor(float param_1, float param_2, float param_3)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x001316BC File Offset: 0x0012F8BC
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142669, XrefRangeStart = 142645, XrefRangeEnd = 142669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Method_Public_Static_Boolean_HSVColor_HSVColor_12(HSVColor param_0, HSVColor param_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_12, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x00131724 File Offset: 0x0012F924
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 142679, RefRangeEnd = 142701, XrefRangeStart = 142679, XrefRangeEnd = 142701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_25()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Single_25, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x00131768 File Offset: 0x0012F968
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_29(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_29, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x001317B0 File Offset: 0x0012F9B0
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_9(float param_1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x001317F8 File Offset: 0x0012F9F8
		// Note: this type is marked as 'beforefieldinit'.
		static HSVColor()
		{
			Il2CppClassPointerStore<HSVColor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "HSVColor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HSVColor>.NativeClassPtr);
			HSVColor.NativeFieldInfoPtr_Flag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, "Flag");
			HSVColor.NativeFieldInfoPtr_H = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, "H");
			HSVColor.NativeFieldInfoPtr_S = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, "S");
			HSVColor.NativeFieldInfoPtr_V = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, "V");
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672281);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672282);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672283);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672284);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672285);
			HSVColor.NativeMethodInfoPtr_get_NormalizedH_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672286);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672287);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672288);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672289);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672290);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672291);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672292);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672293);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672294);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672295);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672296);
			HSVColor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HSVColor_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672297);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672298);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672299);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672300);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672301);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672302);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672303);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672304);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672305);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672306);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672307);
			HSVColor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672308);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672309);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672310);
			HSVColor.NativeMethodInfoPtr_set_NormalizedS_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672311);
			HSVColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672312);
			HSVColor.NativeMethodInfoPtr_set_NormalizedH_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672313);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672314);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672315);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672316);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672317);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672318);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672319);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672320);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672321);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672322);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672323);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672324);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672325);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672326);
			HSVColor.NativeMethodInfoPtr__ctor_Public_Void_RGBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672327);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672328);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672329);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672330);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672331);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672332);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672333);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672334);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672335);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672336);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672337);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672338);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672339);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672340);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672341);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672342);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672343);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672344);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672345);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672346);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672347);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672348);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672349);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672350);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672351);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672352);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672353);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672354);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672355);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672356);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672357);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672358);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672359);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672360);
			HSVColor.NativeMethodInfoPtr_set_NormalizedV_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672361);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672362);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672363);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672364);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672365);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672366);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672367);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672368);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672369);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672370);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672371);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672372);
			HSVColor.NativeMethodInfoPtr_get_NormalizedS_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672373);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672374);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672375);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672376);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672377);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672378);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672379);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672380);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672381);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672382);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672383);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672384);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672385);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672386);
			HSVColor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672387);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672388);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672389);
			HSVColor.NativeMethodInfoPtr__ctor_Public_Void_HSLColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672390);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672391);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672392);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672393);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672394);
			HSVColor.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672395);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672396);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672397);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672398);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672399);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672400);
			HSVColor.NativeMethodInfoPtr_get_NormalizedV_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672401);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672402);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672403);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672404);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672405);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672406);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672407);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672408);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672409);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672410);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672411);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672412);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672413);
			HSVColor.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672414);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672415);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672416);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672417);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672418);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672419);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672420);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672421);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672422);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672423);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672424);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672425);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672426);
			HSVColor.NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672427);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672428);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672429);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672430);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672431);
			HSVColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672432);
			HSVColor.NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672433);
			HSVColor.NativeMethodInfoPtr_Method_Public_Single_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672434);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672435);
			HSVColor.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, 100672436);
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x001324A8 File Offset: 0x001306A8
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HSVColor>.NativeClassPtr, ref this));
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x060038E7 RID: 14567 RVA: 0x001324BC File Offset: 0x001306BC
		// (set) Token: 0x060038E8 RID: 14568 RVA: 0x001324DA File Offset: 0x001306DA
		public unsafe static EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique Flag
		{
			get
			{
				EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique enumPublicSealedvaRGHSRG10HSRGHSHSHSUnique;
				IL2CPP.il2cpp_field_static_get_value(HSVColor.NativeFieldInfoPtr_Flag, (void*)(&enumPublicSealedvaRGHSRG10HSRGHSHSHSUnique));
				return enumPublicSealedvaRGHSRG10HSRGHSHSHSUnique;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HSVColor.NativeFieldInfoPtr_Flag, (void*)(&value));
			}
		}

		// Token: 0x04002DB5 RID: 11701
		private static readonly IntPtr NativeFieldInfoPtr_Flag;

		// Token: 0x04002DB6 RID: 11702
		private static readonly IntPtr NativeFieldInfoPtr_H;

		// Token: 0x04002DB7 RID: 11703
		private static readonly IntPtr NativeFieldInfoPtr_S;

		// Token: 0x04002DB8 RID: 11704
		private static readonly IntPtr NativeFieldInfoPtr_V;

		// Token: 0x04002DB9 RID: 11705
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_0;

		// Token: 0x04002DBA RID: 11706
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_0;

		// Token: 0x04002DBB RID: 11707
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_0;

		// Token: 0x04002DBC RID: 11708
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_0;

		// Token: 0x04002DBD RID: 11709
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_1;

		// Token: 0x04002DBE RID: 11710
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedH_Public_get_Single_0;

		// Token: 0x04002DBF RID: 11711
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_0;

		// Token: 0x04002DC0 RID: 11712
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_1;

		// Token: 0x04002DC1 RID: 11713
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_0;

		// Token: 0x04002DC2 RID: 11714
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_1;

		// Token: 0x04002DC3 RID: 11715
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_0;

		// Token: 0x04002DC4 RID: 11716
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_2;

		// Token: 0x04002DC5 RID: 11717
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_1;

		// Token: 0x04002DC6 RID: 11718
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_1;

		// Token: 0x04002DC7 RID: 11719
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_2;

		// Token: 0x04002DC8 RID: 11720
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

		// Token: 0x04002DC9 RID: 11721
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HSVColor_16;

		// Token: 0x04002DCA RID: 11722
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_1;

		// Token: 0x04002DCB RID: 11723
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

		// Token: 0x04002DCC RID: 11724
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_3;

		// Token: 0x04002DCD RID: 11725
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

		// Token: 0x04002DCE RID: 11726
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_2;

		// Token: 0x04002DCF RID: 11727
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_2;

		// Token: 0x04002DD0 RID: 11728
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

		// Token: 0x04002DD1 RID: 11729
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_3;

		// Token: 0x04002DD2 RID: 11730
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_2;

		// Token: 0x04002DD3 RID: 11731
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_3;

		// Token: 0x04002DD4 RID: 11732
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002DD5 RID: 11733
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_4;

		// Token: 0x04002DD6 RID: 11734
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_2;

		// Token: 0x04002DD7 RID: 11735
		private static readonly IntPtr NativeMethodInfoPtr_set_NormalizedS_Public_set_Void_Single_0;

		// Token: 0x04002DD8 RID: 11736
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04002DD9 RID: 11737
		private static readonly IntPtr NativeMethodInfoPtr_set_NormalizedH_Public_set_Void_Single_0;

		// Token: 0x04002DDA RID: 11738
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_4;

		// Token: 0x04002DDB RID: 11739
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_4;

		// Token: 0x04002DDC RID: 11740
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_5;

		// Token: 0x04002DDD RID: 11741
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_5;

		// Token: 0x04002DDE RID: 11742
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_3;

		// Token: 0x04002DDF RID: 11743
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

		// Token: 0x04002DE0 RID: 11744
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_6;

		// Token: 0x04002DE1 RID: 11745
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

		// Token: 0x04002DE2 RID: 11746
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_3;

		// Token: 0x04002DE3 RID: 11747
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_4;

		// Token: 0x04002DE4 RID: 11748
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_2;

		// Token: 0x04002DE5 RID: 11749
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_3;

		// Token: 0x04002DE6 RID: 11750
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_5;

		// Token: 0x04002DE7 RID: 11751
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RGBColor_0;

		// Token: 0x04002DE8 RID: 11752
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_6;

		// Token: 0x04002DE9 RID: 11753
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_3;

		// Token: 0x04002DEA RID: 11754
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_4;

		// Token: 0x04002DEB RID: 11755
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_7;

		// Token: 0x04002DEC RID: 11756
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_5;

		// Token: 0x04002DED RID: 11757
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_4;

		// Token: 0x04002DEE RID: 11758
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_6;

		// Token: 0x04002DEF RID: 11759
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_4;

		// Token: 0x04002DF0 RID: 11760
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_7;

		// Token: 0x04002DF1 RID: 11761
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_6;

		// Token: 0x04002DF2 RID: 11762
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_8;

		// Token: 0x04002DF3 RID: 11763
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_7;

		// Token: 0x04002DF4 RID: 11764
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_5;

		// Token: 0x04002DF5 RID: 11765
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_6;

		// Token: 0x04002DF6 RID: 11766
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_7;

		// Token: 0x04002DF7 RID: 11767
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_8;

		// Token: 0x04002DF8 RID: 11768
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_8;

		// Token: 0x04002DF9 RID: 11769
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_5;

		// Token: 0x04002DFA RID: 11770
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_9;

		// Token: 0x04002DFB RID: 11771
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_5;

		// Token: 0x04002DFC RID: 11772
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_9;

		// Token: 0x04002DFD RID: 11773
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_8;

		// Token: 0x04002DFE RID: 11774
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4;

		// Token: 0x04002DFF RID: 11775
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_10;

		// Token: 0x04002E00 RID: 11776
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_9;

		// Token: 0x04002E01 RID: 11777
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_6;

		// Token: 0x04002E02 RID: 11778
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_9;

		// Token: 0x04002E03 RID: 11779
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_10;

		// Token: 0x04002E04 RID: 11780
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_10;

		// Token: 0x04002E05 RID: 11781
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_11;

		// Token: 0x04002E06 RID: 11782
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_7;

		// Token: 0x04002E07 RID: 11783
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_8;

		// Token: 0x04002E08 RID: 11784
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_11;

		// Token: 0x04002E09 RID: 11785
		private static readonly IntPtr NativeMethodInfoPtr_set_NormalizedV_Public_set_Void_Single_0;

		// Token: 0x04002E0A RID: 11786
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_10;

		// Token: 0x04002E0B RID: 11787
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_11;

		// Token: 0x04002E0C RID: 11788
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_11;

		// Token: 0x04002E0D RID: 11789
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_12;

		// Token: 0x04002E0E RID: 11790
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_9;

		// Token: 0x04002E0F RID: 11791
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_12;

		// Token: 0x04002E10 RID: 11792
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_13;

		// Token: 0x04002E11 RID: 11793
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_12;

		// Token: 0x04002E12 RID: 11794
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_13;

		// Token: 0x04002E13 RID: 11795
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_12;

		// Token: 0x04002E14 RID: 11796
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_14;

		// Token: 0x04002E15 RID: 11797
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedS_Public_get_Single_0;

		// Token: 0x04002E16 RID: 11798
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_15;

		// Token: 0x04002E17 RID: 11799
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_13;

		// Token: 0x04002E18 RID: 11800
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_14;

		// Token: 0x04002E19 RID: 11801
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5;

		// Token: 0x04002E1A RID: 11802
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6;

		// Token: 0x04002E1B RID: 11803
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_15;

		// Token: 0x04002E1C RID: 11804
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_14;

		// Token: 0x04002E1D RID: 11805
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_7;

		// Token: 0x04002E1E RID: 11806
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_6;

		// Token: 0x04002E1F RID: 11807
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_8;

		// Token: 0x04002E20 RID: 11808
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_15;

		// Token: 0x04002E21 RID: 11809
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_16;

		// Token: 0x04002E22 RID: 11810
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_17;

		// Token: 0x04002E23 RID: 11811
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002E24 RID: 11812
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_7;

		// Token: 0x04002E25 RID: 11813
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_18;

		// Token: 0x04002E26 RID: 11814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HSLColor_0;

		// Token: 0x04002E27 RID: 11815
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_19;

		// Token: 0x04002E28 RID: 11816
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_8;

		// Token: 0x04002E29 RID: 11817
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7;

		// Token: 0x04002E2A RID: 11818
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_20;

		// Token: 0x04002E2B RID: 11819
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_0;

		// Token: 0x04002E2C RID: 11820
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_21;

		// Token: 0x04002E2D RID: 11821
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_13;

		// Token: 0x04002E2E RID: 11822
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_22;

		// Token: 0x04002E2F RID: 11823
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_9;

		// Token: 0x04002E30 RID: 11824
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_9;

		// Token: 0x04002E31 RID: 11825
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedV_Public_get_Single_0;

		// Token: 0x04002E32 RID: 11826
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_14;

		// Token: 0x04002E33 RID: 11827
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8;

		// Token: 0x04002E34 RID: 11828
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_16;

		// Token: 0x04002E35 RID: 11829
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_10;

		// Token: 0x04002E36 RID: 11830
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_10;

		// Token: 0x04002E37 RID: 11831
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_17;

		// Token: 0x04002E38 RID: 11832
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_18;

		// Token: 0x04002E39 RID: 11833
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_16;

		// Token: 0x04002E3A RID: 11834
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_23;

		// Token: 0x04002E3B RID: 11835
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_11;

		// Token: 0x04002E3C RID: 11836
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_19;

		// Token: 0x04002E3D RID: 11837
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_20;

		// Token: 0x04002E3E RID: 11838
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_HSVColor_15;

		// Token: 0x04002E3F RID: 11839
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_24;

		// Token: 0x04002E40 RID: 11840
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_21;

		// Token: 0x04002E41 RID: 11841
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_11;

		// Token: 0x04002E42 RID: 11842
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_22;

		// Token: 0x04002E43 RID: 11843
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_25;

		// Token: 0x04002E44 RID: 11844
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_12;

		// Token: 0x04002E45 RID: 11845
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_1;

		// Token: 0x04002E46 RID: 11846
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_17;

		// Token: 0x04002E47 RID: 11847
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_26;

		// Token: 0x04002E48 RID: 11848
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_13;

		// Token: 0x04002E49 RID: 11849
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_23;

		// Token: 0x04002E4A RID: 11850
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_27;

		// Token: 0x04002E4B RID: 11851
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color32_Byte_PDM_14;

		// Token: 0x04002E4C RID: 11852
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_24;

		// Token: 0x04002E4D RID: 11853
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_28;

		// Token: 0x04002E4E RID: 11854
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_PDM_18;

		// Token: 0x04002E4F RID: 11855
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_10;

		// Token: 0x04002E50 RID: 11856
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0;

		// Token: 0x04002E51 RID: 11857
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_HSVColor_HSVColor_12;

		// Token: 0x04002E52 RID: 11858
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_25;

		// Token: 0x04002E53 RID: 11859
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_29;

		// Token: 0x04002E54 RID: 11860
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9;

		// Token: 0x04002E55 RID: 11861
		[FieldOffset(0)]
		public double H;

		// Token: 0x04002E56 RID: 11862
		[FieldOffset(8)]
		public double S;

		// Token: 0x04002E57 RID: 11863
		[FieldOffset(16)]
		public double V;
	}
}
