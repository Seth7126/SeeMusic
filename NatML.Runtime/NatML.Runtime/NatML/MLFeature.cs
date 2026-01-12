using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace NatML
{
	// Token: 0x02000013 RID: 19
	public class MLFeature : global::Il2CppSystem.Object
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00005570 File Offset: 0x00003770
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLFeature(MLFeatureType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr__ctor_Protected_Void_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000055D4 File Offset: 0x000037D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120341, XrefRangeEnd = 1120353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator MLFeature(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005630 File Offset: 0x00003830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120353, XrefRangeEnd = 1120364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator MLFeature(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000568C File Offset: 0x0000388C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120364, XrefRangeEnd = 1120376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator MLFeature(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000056E8 File Offset: 0x000038E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120376, XrefRangeEnd = 1120385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator MLFeature(Il2CppStructArray<float> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005748 File Offset: 0x00003948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120385, XrefRangeEnd = 1120394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator MLFeature(Il2CppStructArray<int> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000057A8 File Offset: 0x000039A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120394, XrefRangeEnd = 1120398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator MLFeature(Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005808 File Offset: 0x00003A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120398, XrefRangeEnd = 1120409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator MLFeature(WebCamTexture texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_WebCamTexture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005868 File Offset: 0x00003A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120409, XrefRangeEnd = 1120422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator MLFeature(AudioClip clip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_AudioClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000058C8 File Offset: 0x00003AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120422, XrefRangeEnd = 1120432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator MLFeature(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005928 File Offset: 0x00003B28
		// Note: this type is marked as 'beforefieldinit'.
		static MLFeature()
		{
			Il2CppClassPointerStore<MLFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLFeature>.NativeClassPtr);
			MLFeature.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, "type");
			MLFeature.NativeMethodInfoPtr__ctor_Protected_Void_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663350);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663351);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663352);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663353);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663354);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663355);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663356);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_WebCamTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663357);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663358);
			MLFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLFeature>.NativeClassPtr, 100663359);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00002833 File Offset: 0x00000A33
		public MLFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00005A34 File Offset: 0x00003C34
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00005A68 File Offset: 0x00003C68
		public unsafe MLFeatureType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeature.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLFeatureType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLFeature.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_MLFeatureType_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Single_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Int32_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Boolean_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Il2CppStructArray_1_Single_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_Texture2D_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_WebCamTexture_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_AudioClip_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MLFeature_String_0;
	}
}
