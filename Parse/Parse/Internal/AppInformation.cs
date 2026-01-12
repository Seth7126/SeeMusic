using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Parse.Internal
{
	// Token: 0x020000B5 RID: 181
	public class AppInformation : Object
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00023934 File Offset: 0x00021B34
		public unsafe static string Build
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1018866, RefRangeEnd = 1018868, XrefRangeStart = 1018864, XrefRangeEnd = 1018866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_get_Build_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00023970 File Offset: 0x00021B70
		public unsafe static string Version
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018868, XrefRangeEnd = 1018870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_get_Version_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x000239AC File Offset: 0x00021BAC
		public unsafe static string Identifier
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1018873, RefRangeEnd = 1018874, XrefRangeStart = 1018870, XrefRangeEnd = 1018873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_get_Identifier_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x000239E8 File Offset: 0x00021BE8
		public unsafe static string Name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1018876, RefRangeEnd = 1018878, XrefRangeStart = 1018874, XrefRangeEnd = 1018876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_get_Name_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00023A24 File Offset: 0x00021C24
		public unsafe static string CompanyName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018878, XrefRangeEnd = 1018880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_get_CompanyName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00023A60 File Offset: 0x00021C60
		public unsafe static Version ParseVersion
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1018891, RefRangeEnd = 1018895, XrefRangeStart = 1018880, XrefRangeEnd = 1018891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_get_ParseVersion_Internal_Static_get_Version_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00023AA8 File Offset: 0x00021CA8
		public unsafe static string BasePath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018895, XrefRangeEnd = 1018896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_get_BasePath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00023AE4 File Offset: 0x00021CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018896, XrefRangeEnd = 1018915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetRelativeStorageFallbackPath(bool isFallback, string identifier)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isFallback;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(identifier);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_GetRelativeStorageFallbackPath_Public_Static_String_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00023B4C File Offset: 0x00021D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018915, XrefRangeEnd = 1018929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_ProcessExit(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_add_ProcessExit_Public_Static_add_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00023B98 File Offset: 0x00021D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018929, XrefRangeEnd = 1018943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_ProcessExit(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr_remove_ProcessExit_Public_Static_rem_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00023BE4 File Offset: 0x00021DE4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppInformation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppInformation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00023C30 File Offset: 0x00021E30
		// Note: this type is marked as 'beforefieldinit'.
		static AppInformation()
		{
			Il2CppClassPointerStore<AppInformation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Internal", "AppInformation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppInformation>.NativeClassPtr);
			AppInformation.NativeMethodInfoPtr_get_Build_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664101);
			AppInformation.NativeMethodInfoPtr_get_Version_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664102);
			AppInformation.NativeMethodInfoPtr_get_Identifier_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664103);
			AppInformation.NativeMethodInfoPtr_get_Name_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664104);
			AppInformation.NativeMethodInfoPtr_get_CompanyName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664105);
			AppInformation.NativeMethodInfoPtr_get_ParseVersion_Internal_Static_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664106);
			AppInformation.NativeMethodInfoPtr_get_BasePath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664107);
			AppInformation.NativeMethodInfoPtr_GetRelativeStorageFallbackPath_Public_Static_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664108);
			AppInformation.NativeMethodInfoPtr_add_ProcessExit_Public_Static_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664109);
			AppInformation.NativeMethodInfoPtr_remove_ProcessExit_Public_Static_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664110);
			AppInformation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, 100664111);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00002409 File Offset: 0x00000609
		public AppInformation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_get_Build_Public_Static_get_String_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Static_get_String_0;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Static_get_String_0;

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Static_get_String_0;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeMethodInfoPtr_get_CompanyName_Public_Static_get_String_0;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeMethodInfoPtr_get_ParseVersion_Internal_Static_get_Version_0;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeMethodInfoPtr_get_BasePath_Public_Static_get_String_0;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr_GetRelativeStorageFallbackPath_Public_Static_String_Boolean_String_0;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr_add_ProcessExit_Public_Static_add_Void_Action_0;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_remove_ProcessExit_Public_Static_rem_Void_Action_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000B6 RID: 182
		[ObfuscatedName("Parse.Internal.AppInformation/<>c__DisplayClass16_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0 : Object
		{
			// Token: 0x06000679 RID: 1657 RVA: 0x00023D3C File Offset: 0x00021F3C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600067A RID: 1658 RVA: 0x00023D88 File Offset: 0x00021F88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018863, XrefRangeEnd = 1018864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _add_ProcessExit_b__0(Object _, EventArgs __)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(__);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0.NativeMethodInfoPtr__add_ProcessExit_b__0_Internal_Void_Object_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600067B RID: 1659 RVA: 0x00023DFC File Offset: 0x00021FFC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0()
			{
				Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, "<>c__DisplayClass16_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0>.NativeClassPtr);
				AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0>.NativeClassPtr, "value");
				AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0>.NativeClassPtr, 100664112);
				AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0.NativeMethodInfoPtr__add_ProcessExit_b__0_Internal_Void_Object_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0>.NativeClassPtr, 100664113);
			}

			// Token: 0x0600067C RID: 1660 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A8 RID: 424
			// (get) Token: 0x0600067D RID: 1661 RVA: 0x00023E64 File Offset: 0x00022064
			// (set) Token: 0x0600067E RID: 1662 RVA: 0x00023E98 File Offset: 0x00022098
			public unsafe Action value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev0.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004A9 RID: 1193
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040004AA RID: 1194
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004AB RID: 1195
			private static readonly IntPtr NativeMethodInfoPtr__add_ProcessExit_b__0_Internal_Void_Object_EventArgs_0;
		}

		// Token: 0x020000B7 RID: 183
		[ObfuscatedName("Parse.Internal.AppInformation/<>c__DisplayClass17_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1 : Object
		{
			// Token: 0x0600067F RID: 1663 RVA: 0x00023EC0 File Offset: 0x000220C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000680 RID: 1664 RVA: 0x00023F0C File Offset: 0x0002210C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _remove_ProcessExit_b__0(Object _, EventArgs __)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(__);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1.NativeMethodInfoPtr__remove_ProcessExit_b__0_Internal_Void_Object_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000681 RID: 1665 RVA: 0x00023F80 File Offset: 0x00022180
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1()
			{
				Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppInformation>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1>.NativeClassPtr);
				AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1>.NativeClassPtr, "value");
				AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1>.NativeClassPtr, 100664114);
				AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1.NativeMethodInfoPtr__remove_ProcessExit_b__0_Internal_Void_Object_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1>.NativeClassPtr, 100664115);
			}

			// Token: 0x06000682 RID: 1666 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x06000683 RID: 1667 RVA: 0x00023FE8 File Offset: 0x000221E8
			// (set) Token: 0x06000684 RID: 1668 RVA: 0x0002401C File Offset: 0x0002221C
			public unsafe Action value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppInformation.ObjectCompilerGeneratedNPrivateSealedAcvaVo_VoOb__Ev1.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004AC RID: 1196
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040004AD RID: 1197
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004AE RID: 1198
			private static readonly IntPtr NativeMethodInfoPtr__remove_ProcessExit_b__0_Internal_Void_Object_EventArgs_0;
		}
	}
}
