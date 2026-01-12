using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Security.Cryptography;

namespace Internal.Cryptography
{
	// Token: 0x020000AA RID: 170
	public static class OidLookup : Object
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x00023BE4 File Offset: 0x00021DE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 566691, RefRangeEnd = 566694, XrefRangeStart = 566662, XrefRangeEnd = 566691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToFriendlyName(string oid, OidGroup oidGroup, bool fallBackToAllGroups)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oidGroup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fallBackToAllGroups;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.NativeMethodInfoPtr_ToFriendlyName_Public_Static_String_String_OidGroup_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00023C60 File Offset: 0x00021E60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566718, RefRangeEnd = 566719, XrefRangeStart = 566694, XrefRangeEnd = 566718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(friendlyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oidGroup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fallBackToAllGroups;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.NativeMethodInfoPtr_ToOid_Public_Static_String_String_OidGroup_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00023CDC File Offset: 0x00021EDC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldUseCache(OidGroup oidGroup)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oidGroup;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.NativeMethodInfoPtr_ShouldUseCache_Private_Static_Boolean_OidGroup_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00023D30 File Offset: 0x00021F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566745, RefRangeEnd = 566746, XrefRangeStart = 566719, XrefRangeEnd = 566745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NativeOidToFriendlyName(string oid, OidGroup oidGroup, bool fallBackToAllGroups)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oidGroup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fallBackToAllGroups;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.NativeMethodInfoPtr_NativeOidToFriendlyName_Private_Static_String_String_OidGroup_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00023DAC File Offset: 0x00021FAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566772, RefRangeEnd = 566773, XrefRangeStart = 566746, XrefRangeEnd = 566772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NativeFriendlyNameToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(friendlyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oidGroup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fallBackToAllGroups;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.NativeMethodInfoPtr_NativeFriendlyNameToOid_Private_Static_String_String_OidGroup_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00023E28 File Offset: 0x00022028
		// Note: this type is marked as 'beforefieldinit'.
		static OidLookup()
		{
			Il2CppClassPointerStore<OidLookup>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Internal.Cryptography", "OidLookup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OidLookup>.NativeClassPtr);
			OidLookup.NativeFieldInfoPtr_s_lateBoundOidToFriendlyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, "s_lateBoundOidToFriendlyName");
			OidLookup.NativeFieldInfoPtr_s_lateBoundFriendlyNameToOid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, "s_lateBoundFriendlyNameToOid");
			OidLookup.NativeFieldInfoPtr_s_friendlyNameToOid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, "s_friendlyNameToOid");
			OidLookup.NativeFieldInfoPtr_s_oidToFriendlyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, "s_oidToFriendlyName");
			OidLookup.NativeFieldInfoPtr_s_compatOids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, "s_compatOids");
			OidLookup.NativeMethodInfoPtr_ToFriendlyName_Public_Static_String_String_OidGroup_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, 100664132);
			OidLookup.NativeMethodInfoPtr_ToOid_Public_Static_String_String_OidGroup_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, 100664133);
			OidLookup.NativeMethodInfoPtr_ShouldUseCache_Private_Static_Boolean_OidGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, 100664134);
			OidLookup.NativeMethodInfoPtr_NativeOidToFriendlyName_Private_Static_String_String_OidGroup_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, 100664135);
			OidLookup.NativeMethodInfoPtr_NativeFriendlyNameToOid_Private_Static_String_String_OidGroup_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, 100664136);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0000257C File Offset: 0x0000077C
		public OidLookup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00023F20 File Offset: 0x00022120
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00023F4B File Offset: 0x0002214B
		public unsafe static ConcurrentDictionary<string, string> s_lateBoundOidToFriendlyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OidLookup.NativeFieldInfoPtr_s_lateBoundOidToFriendlyName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OidLookup.NativeFieldInfoPtr_s_lateBoundOidToFriendlyName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00023F60 File Offset: 0x00022160
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00023F8B File Offset: 0x0002218B
		public unsafe static ConcurrentDictionary<string, string> s_lateBoundFriendlyNameToOid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OidLookup.NativeFieldInfoPtr_s_lateBoundFriendlyNameToOid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OidLookup.NativeFieldInfoPtr_s_lateBoundFriendlyNameToOid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00023FA0 File Offset: 0x000221A0
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x00023FCB File Offset: 0x000221CB
		public unsafe static Dictionary<string, string> s_friendlyNameToOid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OidLookup.NativeFieldInfoPtr_s_friendlyNameToOid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OidLookup.NativeFieldInfoPtr_s_friendlyNameToOid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00023FE0 File Offset: 0x000221E0
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0002400B File Offset: 0x0002220B
		public unsafe static Dictionary<string, string> s_oidToFriendlyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OidLookup.NativeFieldInfoPtr_s_oidToFriendlyName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OidLookup.NativeFieldInfoPtr_s_oidToFriendlyName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00024020 File Offset: 0x00022220
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0002404B File Offset: 0x0002224B
		public unsafe static Dictionary<string, string> s_compatOids
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OidLookup.NativeFieldInfoPtr_s_compatOids, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OidLookup.NativeFieldInfoPtr_s_compatOids, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeFieldInfoPtr_s_lateBoundOidToFriendlyName;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeFieldInfoPtr_s_lateBoundFriendlyNameToOid;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeFieldInfoPtr_s_friendlyNameToOid;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeFieldInfoPtr_s_oidToFriendlyName;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeFieldInfoPtr_s_compatOids;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_ToFriendlyName_Public_Static_String_String_OidGroup_Boolean_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_ToOid_Public_Static_String_String_OidGroup_Boolean_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_ShouldUseCache_Private_Static_Boolean_OidGroup_0;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr_NativeOidToFriendlyName_Private_Static_String_String_OidGroup_Boolean_0;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_NativeFriendlyNameToOid_Private_Static_String_String_OidGroup_Boolean_0;

		// Token: 0x020000AB RID: 171
		[ObfuscatedName("Internal.Cryptography.OidLookup/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x060006C0 RID: 1728 RVA: 0x00024060 File Offset: 0x00022260
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006C1 RID: 1729 RVA: 0x000240AC File Offset: 0x000222AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566660, XrefRangeEnd = 566661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __cctor_b__10_0(KeyValuePair<string, string> kvp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kvp));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__10_0_Internal_String_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060006C2 RID: 1730 RVA: 0x00024114 File Offset: 0x00022314
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566661, XrefRangeEnd = 566662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __cctor_b__10_1(KeyValuePair<string, string> kvp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kvp));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__10_1_Internal_String_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060006C3 RID: 1731 RVA: 0x0002417C File Offset: 0x0002237C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OidLookup>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664139);
				OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__10_0_Internal_String_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664140);
				OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__10_1_Internal_String_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664141);
			}

			// Token: 0x060006C4 RID: 1732 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019F RID: 415
			// (get) Token: 0x060006C5 RID: 1733 RVA: 0x000241F8 File Offset: 0x000223F8
			// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00024223 File Offset: 0x00022423
			public unsafe static OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OidLookup.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400051E RID: 1310
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400051F RID: 1311
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000520 RID: 1312
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__10_0_Internal_String_KeyValuePair_2_String_String_0;

			// Token: 0x04000521 RID: 1313
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__10_1_Internal_String_KeyValuePair_2_String_String_0;
		}
	}
}
