using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000AB RID: 171
	public class StoreConfiguration : Object
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0001FD3C File Offset: 0x0001DF3C
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0001FD8C File Offset: 0x0001DF8C
		public unsafe AppStore androidStore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreConfiguration.NativeMethodInfoPtr_get_androidStore_Public_get_AppStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreConfiguration.NativeMethodInfoPtr_set_androidStore_Private_set_Void_AppStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001FDE0 File Offset: 0x0001DFE0
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StoreConfiguration(AppStore store)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref store;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreConfiguration.NativeMethodInfoPtr__ctor_Public_Void_AppStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0001FE40 File Offset: 0x0001E040
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1068406, RefRangeEnd = 1068407, XrefRangeStart = 1068367, XrefRangeEnd = 1068406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StoreConfiguration Deserialize(string json)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreConfiguration.NativeMethodInfoPtr_Deserialize_Public_Static_StoreConfiguration_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StoreConfiguration>(intPtr3) : null;
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001FEA0 File Offset: 0x0001E0A0
		// Note: this type is marked as 'beforefieldinit'.
		static StoreConfiguration()
		{
			Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "StoreConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr);
			StoreConfiguration.NativeFieldInfoPtr_field_Private_AppStore_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr, "<androidStore>k__BackingField");
			StoreConfiguration.NativeMethodInfoPtr_get_androidStore_Public_get_AppStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr, 100663931);
			StoreConfiguration.NativeMethodInfoPtr_set_androidStore_Private_set_Void_AppStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr, 100663932);
			StoreConfiguration.NativeMethodInfoPtr__ctor_Public_Void_AppStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr, 100663933);
			StoreConfiguration.NativeMethodInfoPtr_Deserialize_Public_Static_StoreConfiguration_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreConfiguration>.NativeClassPtr, 100663934);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00002510 File Offset: 0x00000710
		public StoreConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0001FF34 File Offset: 0x0001E134
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0001FF5C File Offset: 0x0001E15C
		public unsafe AppStore field_Private_AppStore_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreConfiguration.NativeFieldInfoPtr_field_Private_AppStore_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreConfiguration.NativeFieldInfoPtr_field_Private_AppStore_0)) = value;
			}
		}

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AppStore_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_get_androidStore_Public_get_AppStore_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_set_androidStore_Private_set_Void_AppStore_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AppStore_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Static_StoreConfiguration_String_0;
	}
}
