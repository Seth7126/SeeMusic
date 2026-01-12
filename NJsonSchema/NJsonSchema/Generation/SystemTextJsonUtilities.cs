using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace NJsonSchema.Generation
{
	// Token: 0x02000078 RID: 120
	public static class SystemTextJsonUtilities : Object
	{
		// Token: 0x06000639 RID: 1593 RVA: 0x0001BC04 File Offset: 0x00019E04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080295, RefRangeEnd = 1080296, XrefRangeStart = 1080191, XrefRangeEnd = 1080295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonSerializerSettings ConvertJsonOptionsToNewtonsoftSettings(Object serializerOptions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializerOptions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemTextJsonUtilities.NativeMethodInfoPtr_ConvertJsonOptionsToNewtonsoftSettings_Public_Static_JsonSerializerSettings_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializerSettings>(intPtr3) : null;
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001BC64 File Offset: 0x00019E64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080322, RefRangeEnd = 1080323, XrefRangeStart = 1080296, XrefRangeEnd = 1080322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsCamelCaseEnumNamingPolicy(Object jsonStringEnumConverter)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonStringEnumConverter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemTextJsonUtilities.NativeMethodInfoPtr_IsCamelCaseEnumNamingPolicy_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001BCBC File Offset: 0x00019EBC
		// Note: this type is marked as 'beforefieldinit'.
		static SystemTextJsonUtilities()
		{
			Il2CppClassPointerStore<SystemTextJsonUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "SystemTextJsonUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemTextJsonUtilities>.NativeClassPtr);
			SystemTextJsonUtilities.NativeMethodInfoPtr_ConvertJsonOptionsToNewtonsoftSettings_Public_Static_JsonSerializerSettings_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemTextJsonUtilities>.NativeClassPtr, 100663777);
			SystemTextJsonUtilities.NativeMethodInfoPtr_IsCamelCaseEnumNamingPolicy_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemTextJsonUtilities>.NativeClassPtr, 100663778);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00002344 File Offset: 0x00000544
		public SystemTextJsonUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_ConvertJsonOptionsToNewtonsoftSettings_Public_Static_JsonSerializerSettings_Object_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_IsCamelCaseEnumNamingPolicy_Private_Static_Boolean_Object_0;

		// Token: 0x02000079 RID: 121
		public sealed class SystemTextJsonContractResolver : DefaultContractResolver
		{
			// Token: 0x0600063D RID: 1597 RVA: 0x0001BD14 File Offset: 0x00019F14
			// Note: this type is marked as 'beforefieldinit'.
			static SystemTextJsonContractResolver()
			{
				Il2CppClassPointerStore<SystemTextJsonUtilities.SystemTextJsonContractResolver>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SystemTextJsonUtilities>.NativeClassPtr, "SystemTextJsonContractResolver");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemTextJsonUtilities.SystemTextJsonContractResolver>.NativeClassPtr);
			}

			// Token: 0x0600063E RID: 1598 RVA: 0x0000E3F0 File Offset: 0x0000C5F0
			public SystemTextJsonContractResolver(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x0200007A RID: 122
		[ObfuscatedName("NJsonSchema.Generation.SystemTextJsonUtilities/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique : Object
		{
			// Token: 0x0600063F RID: 1599 RVA: 0x0001BD34 File Offset: 0x00019F34
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000640 RID: 1600 RVA: 0x0001BD80 File Offset: 0x00019F80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080182, XrefRangeEnd = 1080187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ConvertJsonOptionsToNewtonsoftSettings_b__0_0(Object c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeMethodInfoPtr__ConvertJsonOptionsToNewtonsoftSettings_b__0_0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000641 RID: 1601 RVA: 0x0001BDE8 File Offset: 0x00019FE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080187, XrefRangeEnd = 1080191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsCamelCaseEnumNamingPolicy_b__1_0(FieldInfo x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeMethodInfoPtr__IsCamelCaseEnumNamingPolicy_b__1_0_Internal_Boolean_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000642 RID: 1602 RVA: 0x0001BE50 File Offset: 0x0001A050
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique()
			{
				Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SystemTextJsonUtilities>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr);
				SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr, "<>9");
				SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr, "<>9__0_0");
				SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr, "<>9__1_0");
				SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr, 100663780);
				SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeMethodInfoPtr__ConvertJsonOptionsToNewtonsoftSettings_b__0_0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr, 100663781);
				SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeMethodInfoPtr__IsCamelCaseEnumNamingPolicy_b__1_0_Internal_Boolean_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>.NativeClassPtr, 100663782);
			}

			// Token: 0x06000643 RID: 1603 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000253 RID: 595
			// (get) Token: 0x06000644 RID: 1604 RVA: 0x0001BEF4 File Offset: 0x0001A0F4
			// (set) Token: 0x06000645 RID: 1605 RVA: 0x0001BF1F File Offset: 0x0001A11F
			public unsafe static SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000254 RID: 596
			// (get) Token: 0x06000646 RID: 1606 RVA: 0x0001BF34 File Offset: 0x0001A134
			// (set) Token: 0x06000647 RID: 1607 RVA: 0x0001BF5F File Offset: 0x0001A15F
			public unsafe static Func<Object, bool> __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000255 RID: 597
			// (get) Token: 0x06000648 RID: 1608 RVA: 0x0001BF74 File Offset: 0x0001A174
			// (set) Token: 0x06000649 RID: 1609 RVA: 0x0001BF9F File Offset: 0x0001A19F
			public unsafe static Func<FieldInfo, bool> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FieldInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SystemTextJsonUtilities.ObjectCompilerGeneratedNPrivateSealedObFu2BoObFiFu2BoUnique.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003D3 RID: 979
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003D4 RID: 980
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x040003D5 RID: 981
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x040003D6 RID: 982
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003D7 RID: 983
			private static readonly IntPtr NativeMethodInfoPtr__ConvertJsonOptionsToNewtonsoftSettings_b__0_0_Internal_Boolean_Object_0;

			// Token: 0x040003D8 RID: 984
			private static readonly IntPtr NativeMethodInfoPtr__IsCamelCaseEnumNamingPolicy_b__1_0_Internal_Boolean_FieldInfo_0;
		}

		// Token: 0x0200007B RID: 123
		[ObfuscatedName("NJsonSchema.Generation.SystemTextJsonUtilities/<>o__0")]
		public static class __o__0 : Object
		{
			// Token: 0x0600064A RID: 1610 RVA: 0x0001BFB4 File Offset: 0x0001A1B4
			// Note: this type is marked as 'beforefieldinit'.
			static __o__0()
			{
				Il2CppClassPointerStore<SystemTextJsonUtilities.__o__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SystemTextJsonUtilities>.NativeClassPtr, "<>o__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemTextJsonUtilities.__o__0>.NativeClassPtr);
				SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemTextJsonUtilities.__o__0>.NativeClassPtr, "<>p__0");
				SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemTextJsonUtilities.__o__0>.NativeClassPtr, "<>p__1");
				SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemTextJsonUtilities.__o__0>.NativeClassPtr, "<>p__2");
			}

			// Token: 0x0600064B RID: 1611 RVA: 0x00002344 File Offset: 0x00000544
			public __o__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000256 RID: 598
			// (get) Token: 0x0600064C RID: 1612 RVA: 0x0001C01C File Offset: 0x0001A21C
			// (set) Token: 0x0600064D RID: 1613 RVA: 0x0001C047 File Offset: 0x0001A247
			public unsafe static CallSite<Func<CallSite, Type, Object, SystemTextJsonUtilities.SystemTextJsonContractResolver>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, SystemTextJsonUtilities.SystemTextJsonContractResolver>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000257 RID: 599
			// (get) Token: 0x0600064E RID: 1614 RVA: 0x0001C05C File Offset: 0x0001A25C
			// (set) Token: 0x0600064F RID: 1615 RVA: 0x0001C087 File Offset: 0x0001A287
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000258 RID: 600
			// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001C09C File Offset: 0x0001A29C
			// (set) Token: 0x06000651 RID: 1617 RVA: 0x0001C0C7 File Offset: 0x0001A2C7
			public unsafe static CallSite<Func<CallSite, Object, IEnumerable>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, IEnumerable>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SystemTextJsonUtilities.__o__0.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003D9 RID: 985
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040003DA RID: 986
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040003DB RID: 987
			private static readonly IntPtr NativeFieldInfoPtr___p__2;
		}
	}
}
