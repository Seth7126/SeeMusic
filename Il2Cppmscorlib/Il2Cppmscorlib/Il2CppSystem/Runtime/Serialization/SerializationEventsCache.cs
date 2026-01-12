using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Concurrent;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004BC RID: 1212
	public static class SerializationEventsCache : Object
	{
		// Token: 0x06003A91 RID: 14993 RVA: 0x00143574 File Offset: 0x00141774
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1327078, RefRangeEnd = 1327085, XrefRangeStart = 1327044, XrefRangeEnd = 1327078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SerializationEvents GetSerializationEventsForType(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEventsCache.NativeMethodInfoPtr_GetSerializationEventsForType_Internal_Static_SerializationEvents_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationEvents>(intPtr3) : null;
			}
		}

		// Token: 0x06003A92 RID: 14994 RVA: 0x001435D4 File Offset: 0x001417D4
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationEventsCache()
		{
			Il2CppClassPointerStore<SerializationEventsCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SerializationEventsCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationEventsCache>.NativeClassPtr);
			SerializationEventsCache.NativeFieldInfoPtr_s_cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEventsCache>.NativeClassPtr, "s_cache");
			SerializationEventsCache.NativeMethodInfoPtr_GetSerializationEventsForType_Internal_Static_SerializationEvents_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEventsCache>.NativeClassPtr, 100671394);
		}

		// Token: 0x06003A93 RID: 14995 RVA: 0x0000215C File Offset: 0x0000035C
		public SerializationEventsCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003A94 RID: 14996 RVA: 0x0014362C File Offset: 0x0014182C
		// (set) Token: 0x06003A95 RID: 14997 RVA: 0x00143657 File Offset: 0x00141857
		public unsafe static ConcurrentDictionary<Type, SerializationEvents> s_cache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SerializationEventsCache.NativeFieldInfoPtr_s_cache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<Type, SerializationEvents>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SerializationEventsCache.NativeFieldInfoPtr_s_cache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040031CC RID: 12748
		private static readonly IntPtr NativeFieldInfoPtr_s_cache;

		// Token: 0x040031CD RID: 12749
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializationEventsForType_Internal_Static_SerializationEvents_Type_0;

		// Token: 0x020004BD RID: 1213
		[ObfuscatedName("System.Runtime.Serialization.SerializationEventsCache/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique : Object
		{
			// Token: 0x06003A96 RID: 14998 RVA: 0x0014366C File Offset: 0x0014186C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003A97 RID: 14999 RVA: 0x001436B8 File Offset: 0x001418B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327017, XrefRangeEnd = 1327044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SerializationEvents _GetSerializationEventsForType_b__1_0(Type type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeMethodInfoPtr__GetSerializationEventsForType_b__1_0_Internal_SerializationEvents_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationEvents>(intPtr3) : null;
				}
			}

			// Token: 0x06003A98 RID: 15000 RVA: 0x00143728 File Offset: 0x00141928
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique()
			{
				Il2CppClassPointerStore<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SerializationEventsCache>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>.NativeClassPtr);
				SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>.NativeClassPtr, "<>9");
				SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>.NativeClassPtr, "<>9__1_0");
				SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>.NativeClassPtr, 100671397);
				SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeMethodInfoPtr__GetSerializationEventsForType_b__1_0_Internal_SerializationEvents_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>.NativeClassPtr, 100671398);
			}

			// Token: 0x06003A99 RID: 15001 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D7C RID: 3452
			// (get) Token: 0x06003A9A RID: 15002 RVA: 0x001437A4 File Offset: 0x001419A4
			// (set) Token: 0x06003A9B RID: 15003 RVA: 0x001437CF File Offset: 0x001419CF
			public unsafe static SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D7D RID: 3453
			// (get) Token: 0x06003A9C RID: 15004 RVA: 0x001437E4 File Offset: 0x001419E4
			// (set) Token: 0x06003A9D RID: 15005 RVA: 0x0014380F File Offset: 0x00141A0F
			public unsafe static Func<Type, SerializationEvents> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, SerializationEvents>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SerializationEventsCache.ObjectCompilerGeneratedNPrivateSealedObFu2TySeUnique.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040031CE RID: 12750
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040031CF RID: 12751
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x040031D0 RID: 12752
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040031D1 RID: 12753
			private static readonly IntPtr NativeMethodInfoPtr__GetSerializationEventsForType_b__1_0_Internal_SerializationEvents_Type_0;
		}
	}
}
