using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Parse.Common.Internal
{
	// Token: 0x020000D8 RID: 216
	public class ParseModuleController : Object
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0002A5B4 File Offset: 0x000287B4
		public unsafe static ParseModuleController Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020243, XrefRangeEnd = 1020247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseModuleController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseModuleController>(intPtr3) : null;
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002A5FC File Offset: 0x000287FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1020259, RefRangeEnd = 1020260, XrefRangeStart = 1020247, XrefRangeEnd = 1020259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterModule(IParseModule module)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(module);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.NativeMethodInfoPtr_RegisterModule_Public_Void_IParseModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002A658 File Offset: 0x00028858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020260, XrefRangeEnd = 1020350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanForModules()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.NativeMethodInfoPtr_ScanForModules_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002A69C File Offset: 0x0002889C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020350, XrefRangeEnd = 1020356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0002A6E0 File Offset: 0x000288E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1020378, RefRangeEnd = 1020379, XrefRangeStart = 1020356, XrefRangeEnd = 1020378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseDidInitialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.NativeMethodInfoPtr_ParseDidInitialize_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0002A724 File Offset: 0x00028924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020379, XrefRangeEnd = 1020393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseModuleController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0002A770 File Offset: 0x00028970
		// Note: this type is marked as 'beforefieldinit'.
		static ParseModuleController()
		{
			Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "ParseModuleController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr);
			ParseModuleController.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, "instance");
			ParseModuleController.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, "mutex");
			ParseModuleController.NativeFieldInfoPtr_modules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, "modules");
			ParseModuleController.NativeFieldInfoPtr_isParseInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, "isParseInitialized");
			ParseModuleController.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseModuleController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, 100664257);
			ParseModuleController.NativeMethodInfoPtr_RegisterModule_Public_Void_IParseModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, 100664258);
			ParseModuleController.NativeMethodInfoPtr_ScanForModules_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, 100664259);
			ParseModuleController.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, 100664260);
			ParseModuleController.NativeMethodInfoPtr_ParseDidInitialize_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, 100664261);
			ParseModuleController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, 100664262);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00002409 File Offset: 0x00000609
		public ParseModuleController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0002A868 File Offset: 0x00028A68
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x0002A893 File Offset: 0x00028A93
		public unsafe static ParseModuleController instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseModuleController.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseModuleController>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseModuleController.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0002A8A8 File Offset: 0x00028AA8
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0002A8DC File Offset: 0x00028ADC
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleController.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleController.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0002A904 File Offset: 0x00028B04
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0002A938 File Offset: 0x00028B38
		public unsafe List<IParseModule> modules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleController.NativeFieldInfoPtr_modules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IParseModule>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleController.NativeFieldInfoPtr_modules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x0002A960 File Offset: 0x00028B60
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0002A988 File Offset: 0x00028B88
		public unsafe bool isParseInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleController.NativeFieldInfoPtr_isParseInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleController.NativeFieldInfoPtr_isParseInitialized)) = value;
			}
		}

		// Token: 0x04000588 RID: 1416
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000589 RID: 1417
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x0400058A RID: 1418
		private static readonly IntPtr NativeFieldInfoPtr_modules;

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeFieldInfoPtr_isParseInitialized;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseModuleController_0;

		// Token: 0x0400058D RID: 1421
		private static readonly IntPtr NativeMethodInfoPtr_RegisterModule_Public_Void_IParseModule_0;

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeMethodInfoPtr_ScanForModules_Public_Void_0;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000590 RID: 1424
		private static readonly IntPtr NativeMethodInfoPtr_ParseDidInitialize_Public_Void_0;

		// Token: 0x04000591 RID: 1425
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000D9 RID: 217
		[ObfuscatedName("Parse.Common.Internal.ParseModuleController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique : Object
		{
			// Token: 0x06000804 RID: 2052 RVA: 0x0002A9AC File Offset: 0x00028BAC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000805 RID: 2053 RVA: 0x0002A9F8 File Offset: 0x00028BF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020234, XrefRangeEnd = 1020237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<ParseModuleAttribute> _ScanForModules_b__7_0(Assembly asm)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asm);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ScanForModules_b__7_0_Internal_IEnumerable_1_ParseModuleAttribute_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ParseModuleAttribute>>(intPtr3) : null;
				}
			}

			// Token: 0x06000806 RID: 2054 RVA: 0x0002AA68 File Offset: 0x00028C68
			[CallerCount(0)]
			public unsafe Type _ScanForModules_b__7_1(ParseModuleAttribute attr)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(attr);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ScanForModules_b__7_1_Internal_Type_ParseModuleAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x06000807 RID: 2055 RVA: 0x0002AAD8 File Offset: 0x00028CD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020237, XrefRangeEnd = 1020243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ScanForModules_b__7_2(Type type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ScanForModules_b__7_2_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000808 RID: 2056 RVA: 0x0002AB40 File Offset: 0x00028D40
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique()
			{
				Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseModuleController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr);
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, "<>9");
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, "<>9__7_0");
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, "<>9__7_1");
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, "<>9__7_2");
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, 100664265);
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ScanForModules_b__7_0_Internal_IEnumerable_1_ParseModuleAttribute_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, 100664266);
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ScanForModules_b__7_1_Internal_Type_ParseModuleAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, 100664267);
				ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeMethodInfoPtr__ScanForModules_b__7_2_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>.NativeClassPtr, 100664268);
			}

			// Token: 0x06000809 RID: 2057 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700022F RID: 559
			// (get) Token: 0x0600080A RID: 2058 RVA: 0x0002AC0C File Offset: 0x00028E0C
			// (set) Token: 0x0600080B RID: 2059 RVA: 0x0002AC37 File Offset: 0x00028E37
			public unsafe static ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000230 RID: 560
			// (get) Token: 0x0600080C RID: 2060 RVA: 0x0002AC4C File Offset: 0x00028E4C
			// (set) Token: 0x0600080D RID: 2061 RVA: 0x0002AC77 File Offset: 0x00028E77
			public unsafe static Func<Assembly, IEnumerable<ParseModuleAttribute>> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Assembly, IEnumerable<ParseModuleAttribute>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000231 RID: 561
			// (get) Token: 0x0600080E RID: 2062 RVA: 0x0002AC8C File Offset: 0x00028E8C
			// (set) Token: 0x0600080F RID: 2063 RVA: 0x0002ACB7 File Offset: 0x00028EB7
			public unsafe static Func<ParseModuleAttribute, Type> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseModuleAttribute, Type>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000232 RID: 562
			// (get) Token: 0x06000810 RID: 2064 RVA: 0x0002ACCC File Offset: 0x00028ECC
			// (set) Token: 0x06000811 RID: 2065 RVA: 0x0002ACF7 File Offset: 0x00028EF7
			public unsafe static Func<Type, bool> __9__7_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseModuleController.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1PaTyFu2Unique.NativeFieldInfoPtr___9__7_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000592 RID: 1426
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000593 RID: 1427
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04000594 RID: 1428
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04000595 RID: 1429
			private static readonly IntPtr NativeFieldInfoPtr___9__7_2;

			// Token: 0x04000596 RID: 1430
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000597 RID: 1431
			private static readonly IntPtr NativeMethodInfoPtr__ScanForModules_b__7_0_Internal_IEnumerable_1_ParseModuleAttribute_Assembly_0;

			// Token: 0x04000598 RID: 1432
			private static readonly IntPtr NativeMethodInfoPtr__ScanForModules_b__7_1_Internal_Type_ParseModuleAttribute_0;

			// Token: 0x04000599 RID: 1433
			private static readonly IntPtr NativeMethodInfoPtr__ScanForModules_b__7_2_Internal_Boolean_Type_0;
		}
	}
}
