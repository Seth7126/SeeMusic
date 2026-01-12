using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class TMP_Asset : ScriptableObject
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000F594 File Offset: 0x0000D794
		public unsafe int instanceID
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 907366, RefRangeEnd = 907378, XrefRangeStart = 907365, XrefRangeEnd = 907366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Asset.NativeMethodInfoPtr_get_instanceID_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000F5E4 File Offset: 0x0000D7E4
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_Asset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Asset.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000F630 File Offset: 0x0000D830
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Asset()
		{
			Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Asset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr);
			TMP_Asset.NativeFieldInfoPtr_m_InstanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr, "m_InstanceID");
			TMP_Asset.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr, "hashCode");
			TMP_Asset.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr, "material");
			TMP_Asset.NativeFieldInfoPtr_materialHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr, "materialHashCode");
			TMP_Asset.NativeMethodInfoPtr_get_instanceID_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr, 100663581);
			TMP_Asset.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Asset>.NativeClassPtr, 100663582);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000F6D8 File Offset: 0x0000D8D8
		public TMP_Asset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000F70C File Offset: 0x0000D90C
		public unsafe int m_InstanceID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_m_InstanceID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_m_InstanceID)) = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000F730 File Offset: 0x0000D930
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000F758 File Offset: 0x0000D958
		public unsafe int hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_hashCode)) = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000F77C File Offset: 0x0000D97C
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000F7B0 File Offset: 0x0000D9B0
		public unsafe Material material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000F7D8 File Offset: 0x0000D9D8
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000F800 File Offset: 0x0000DA00
		public unsafe int materialHashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_materialHashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Asset.NativeFieldInfoPtr_materialHashCode)) = value;
			}
		}

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeFieldInfoPtr_m_InstanceID;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeFieldInfoPtr_hashCode;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeFieldInfoPtr_material;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeFieldInfoPtr_materialHashCode;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeMethodInfoPtr_get_instanceID_Public_get_Int32_0;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
