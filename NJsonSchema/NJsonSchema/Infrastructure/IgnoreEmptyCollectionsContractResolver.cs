using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace NJsonSchema.Infrastructure
{
	// Token: 0x0200003B RID: 59
	public sealed class IgnoreEmptyCollectionsContractResolver : PropertyRenameAndIgnoreSerializerContractResolver
	{
		// Token: 0x06000280 RID: 640 RVA: 0x0000DA80 File Offset: 0x0000BC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072727, XrefRangeEnd = 1072756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memberSerialization;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IgnoreEmptyCollectionsContractResolver.NativeMethodInfoPtr_CreateProperty_Protected_Virtual_JsonProperty_MemberInfo_MemberSerialization_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000DB00 File Offset: 0x0000BD00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072756, XrefRangeEnd = 1072775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IgnoreEmptyCollectionsContractResolver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IgnoreEmptyCollectionsContractResolver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000DB4C File Offset: 0x0000BD4C
		// Note: this type is marked as 'beforefieldinit'.
		static IgnoreEmptyCollectionsContractResolver()
		{
			Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Infrastructure", "IgnoreEmptyCollectionsContractResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver>.NativeClassPtr);
			IgnoreEmptyCollectionsContractResolver.NativeMethodInfoPtr_CreateProperty_Protected_Virtual_JsonProperty_MemberInfo_MemberSerialization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver>.NativeClassPtr, 100663568);
			IgnoreEmptyCollectionsContractResolver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver>.NativeClassPtr, 100663569);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000DBA4 File Offset: 0x0000BDA4
		public IgnoreEmptyCollectionsContractResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_CreateProperty_Protected_Virtual_JsonProperty_MemberInfo_MemberSerialization_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200003C RID: 60
		[ObfuscatedName("NJsonSchema.Infrastructure.IgnoreEmptyCollectionsContractResolver/<>c__DisplayClass0_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedJsprUnique : Object
		{
			// Token: 0x06000284 RID: 644 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedJsprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000285 RID: 645 RVA: 0x0000DBFC File Offset: 0x0000BDFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072716, XrefRangeEnd = 1072727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CreateProperty_b__0(Object instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__CreateProperty_b__0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000286 RID: 646 RVA: 0x0000DC64 File Offset: 0x0000BE64
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedJsprUnique()
			{
				Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr);
				IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr, "property");
				IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr, 100663570);
				IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__CreateProperty_b__0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr, 100663571);
			}

			// Token: 0x06000287 RID: 647 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedJsprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x06000288 RID: 648 RVA: 0x0000DCCC File Offset: 0x0000BECC
			// (set) Token: 0x06000289 RID: 649 RVA: 0x0000DD00 File Offset: 0x0000BF00
			public unsafe JsonProperty property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeFieldInfoPtr_property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IgnoreEmptyCollectionsContractResolver.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeFieldInfoPtr_property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001AD RID: 429
			private static readonly IntPtr NativeFieldInfoPtr_property;

			// Token: 0x040001AE RID: 430
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001AF RID: 431
			private static readonly IntPtr NativeMethodInfoPtr__CreateProperty_b__0_Internal_Boolean_Object_0;
		}
	}
}
