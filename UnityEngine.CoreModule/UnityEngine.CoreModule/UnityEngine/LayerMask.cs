using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200058D RID: 1421
	[StructLayout(2)]
	public struct LayerMask
	{
		// Token: 0x06001D66 RID: 7526 RVA: 0x0005DBA0 File Offset: 0x0005BDA0
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 659101, RefRangeEnd = 659137, XrefRangeStart = 659101, XrefRangeEnd = 659137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator int(LayerMask mask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerMask.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_LayerMask_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0005DBF4 File Offset: 0x0005BDF4
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 659101, RefRangeEnd = 659137, XrefRangeStart = 659101, XrefRangeEnd = 659137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator LayerMask(int intVal)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intVal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerMask.NativeMethodInfoPtr_op_Implicit_Public_Static_LayerMask_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x0005DC48 File Offset: 0x0005BE48
		// (set) Token: 0x06001D6E RID: 7534 RVA: 0x0005DE2D File Offset: 0x0005C02D
		public unsafe int value
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerMask.NativeMethodInfoPtr_get_value_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Mask = value;
			}
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x0005DC8C File Offset: 0x0005BE8C
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 808327, RefRangeEnd = 808382, XrefRangeStart = 808325, XrefRangeEnd = 808327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NameToLayer(string layerName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(layerName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerMask.NativeMethodInfoPtr_NameToLayer_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0005DCE4 File Offset: 0x0005BEE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 808385, RefRangeEnd = 808386, XrefRangeStart = 808382, XrefRangeEnd = 808385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMask(Il2CppStringArray layerNames = null)
		{
			if (layerNames == null)
			{
				layerNames = new Il2CppStringArray(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(layerNames);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerMask.NativeMethodInfoPtr_GetMask_Public_Static_Int32_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0005DD51 File Offset: 0x0005BF51
		public static int GetMask(params string[] layerNames)
		{
			return LayerMask.GetMask(new Il2CppStringArray(layerNames));
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0005DD64 File Offset: 0x0005BF64
		// Note: this type is marked as 'beforefieldinit'.
		static LayerMask()
		{
			Il2CppClassPointerStore<LayerMask>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "LayerMask");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerMask>.NativeClassPtr);
			LayerMask.NativeFieldInfoPtr_m_Mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerMask>.NativeClassPtr, "m_Mask");
			LayerMask.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerMask>.NativeClassPtr, 100665426);
			LayerMask.NativeMethodInfoPtr_op_Implicit_Public_Static_LayerMask_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerMask>.NativeClassPtr, 100665427);
			LayerMask.NativeMethodInfoPtr_get_value_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerMask>.NativeClassPtr, 100665428);
			LayerMask.NativeMethodInfoPtr_NameToLayer_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerMask>.NativeClassPtr, 100665429);
			LayerMask.NativeMethodInfoPtr_GetMask_Public_Static_Int32_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerMask>.NativeClassPtr, 100665430);
			LayerMask.LayerToNameDelegateField = IL2CPP.ResolveICall<LayerMask.LayerToNameDelegate>("UnityEngine.LayerMask::LayerToName");
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x0005DE1B File Offset: 0x0005C01B
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayerMask>.NativeClassPtr, ref this));
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x0005DE38 File Offset: 0x0005C038
		public static string LayerToName(int layer)
		{
			IntPtr intPtr = LayerMask.LayerToNameDelegateField(layer);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0400125D RID: 4701
		private static readonly IntPtr NativeFieldInfoPtr_m_Mask;

		// Token: 0x0400125E RID: 4702
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_LayerMask_0;

		// Token: 0x0400125F RID: 4703
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_LayerMask_Int32_0;

		// Token: 0x04001260 RID: 4704
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Int32_0;

		// Token: 0x04001261 RID: 4705
		private static readonly IntPtr NativeMethodInfoPtr_NameToLayer_Public_Static_Int32_String_0;

		// Token: 0x04001262 RID: 4706
		private static readonly IntPtr NativeMethodInfoPtr_GetMask_Public_Static_Int32_Il2CppStringArray_0;

		// Token: 0x04001263 RID: 4707
		[FieldOffset(0)]
		public int m_Mask;

		// Token: 0x04001264 RID: 4708
		private static readonly LayerMask.LayerToNameDelegate LayerToNameDelegateField;

		// Token: 0x0200058E RID: 1422
		// (Invoke) Token: 0x06001D71 RID: 7537
		private delegate IntPtr LayerToNameDelegate(int layer);
	}
}
