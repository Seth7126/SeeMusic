using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000CC RID: 204
	[StructLayout(2)]
	public struct SortingLayer
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		public unsafe int id
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_get_id_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000C824 File Offset: 0x0000AA24
		public unsafe int value
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 749423, RefRangeEnd = 749427, XrefRangeStart = 749421, XrefRangeEnd = 749423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_get_value_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000C868 File Offset: 0x0000AA68
		public unsafe static Il2CppStructArray<SortingLayer> layers
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 749433, RefRangeEnd = 749438, XrefRangeStart = 749427, XrefRangeEnd = 749433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_get_layers_Public_Static_get_Il2CppStructArray_1_SortingLayer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<SortingLayer>>(intPtr3) : null;
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 749438, XrefRangeEnd = 749440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> GetSortingLayerIDsInternal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_GetSortingLayerIDsInternal_Private_Static_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000C8F8 File Offset: 0x0000AAF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 749442, RefRangeEnd = 749444, XrefRangeStart = 749440, XrefRangeEnd = 749442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLayerValueFromID(int id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_GetLayerValueFromID_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000C94C File Offset: 0x0000AB4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749446, RefRangeEnd = 749447, XrefRangeStart = 749444, XrefRangeEnd = 749446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NameToID(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_NameToID_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000C9A4 File Offset: 0x0000ABA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 749449, RefRangeEnd = 749451, XrefRangeStart = 749447, XrefRangeEnd = 749449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string IDToName(int id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_IDToName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749453, RefRangeEnd = 749454, XrefRangeStart = 749451, XrefRangeEnd = 749453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid(int id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayer.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000CA48 File Offset: 0x0000AC48
		// Note: this type is marked as 'beforefieldinit'.
		static SortingLayer()
		{
			Il2CppClassPointerStore<SortingLayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SortingLayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr);
			SortingLayer.NativeFieldInfoPtr_m_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, "m_Id");
			SortingLayer.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663507);
			SortingLayer.NativeMethodInfoPtr_get_value_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663508);
			SortingLayer.NativeMethodInfoPtr_get_layers_Public_Static_get_Il2CppStructArray_1_SortingLayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663509);
			SortingLayer.NativeMethodInfoPtr_GetSortingLayerIDsInternal_Private_Static_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663510);
			SortingLayer.NativeMethodInfoPtr_GetLayerValueFromID_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663511);
			SortingLayer.NativeMethodInfoPtr_NameToID_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663512);
			SortingLayer.NativeMethodInfoPtr_IDToName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663513);
			SortingLayer.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, 100663514);
			SortingLayer.GetLayerValueFromNameDelegateField = IL2CPP.ResolveICall<SortingLayer.GetLayerValueFromNameDelegate>("UnityEngine.SortingLayer::GetLayerValueFromName");
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000CB3B File Offset: 0x0000AD3B
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SortingLayer>.NativeClassPtr, ref this));
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000CB50 File Offset: 0x0000AD50
		public string name
		{
			get
			{
				return SortingLayer.IDToName(this.m_Id);
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000CB6D File Offset: 0x0000AD6D
		public static int GetLayerValueFromName(string name)
		{
			return SortingLayer.GetLayerValueFromNameDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeFieldInfoPtr_m_Id;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Int32_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_get_layers_Public_Static_get_Il2CppStructArray_1_SortingLayer_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_GetSortingLayerIDsInternal_Private_Static_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_GetLayerValueFromID_Public_Static_Int32_Int32_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_NameToID_Public_Static_Int32_String_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_IDToName_Public_Static_String_Int32_0;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Static_Boolean_Int32_0;

		// Token: 0x0400028C RID: 652
		[FieldOffset(0)]
		public int m_Id;

		// Token: 0x0400028D RID: 653
		private static readonly SortingLayer.GetLayerValueFromNameDelegate GetLayerValueFromNameDelegateField;

		// Token: 0x020000CD RID: 205
		// (Invoke) Token: 0x06000366 RID: 870
		private delegate int GetLayerValueFromNameDelegate(IntPtr name);
	}
}
