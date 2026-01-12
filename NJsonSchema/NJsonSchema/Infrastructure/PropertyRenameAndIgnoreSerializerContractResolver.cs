using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace NJsonSchema.Infrastructure
{
	// Token: 0x0200003E RID: 62
	public class PropertyRenameAndIgnoreSerializerContractResolver : DefaultContractResolver
	{
		// Token: 0x06000298 RID: 664 RVA: 0x0000E0A8 File Offset: 0x0000C2A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyRenameAndIgnoreSerializerContractResolver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1072851, RefRangeEnd = 1072857, XrefRangeStart = 1072832, XrefRangeEnd = 1072851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenameProperty(Type type, string propertyName, string newJsonPropertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newJsonPropertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_RenameProperty_Public_Void_Type_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000E180 File Offset: 0x0000C380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1072906, RefRangeEnd = 1072907, XrefRangeStart = 1072857, XrefRangeEnd = 1072906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_CreateProperty_Protected_Virtual_JsonProperty_MemberInfo_MemberSerialization_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000E20C File Offset: 0x0000C40C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072907, XrefRangeEnd = 1072916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsIgnored(Type type, string jsonPropertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(jsonPropertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_IsIgnored_Private_Boolean_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000E28C File Offset: 0x0000C48C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072916, XrefRangeEnd = 1072922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRenamed(Type type, string jsonPropertyName, out string newJsonPropertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(jsonPropertyName);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_IsRenamed_Private_Boolean_Type_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			newJsonPropertyName = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000E334 File Offset: 0x0000C534
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyRenameAndIgnoreSerializerContractResolver()
		{
			Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Infrastructure", "PropertyRenameAndIgnoreSerializerContractResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr);
			PropertyRenameAndIgnoreSerializerContractResolver.NativeFieldInfoPtr__ignores = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, "_ignores");
			PropertyRenameAndIgnoreSerializerContractResolver.NativeFieldInfoPtr__renames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, "_renames");
			PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, 100663578);
			PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_RenameProperty_Public_Void_Type_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, 100663579);
			PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_CreateProperty_Protected_Virtual_JsonProperty_MemberInfo_MemberSerialization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, 100663580);
			PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_IsIgnored_Private_Boolean_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, 100663581);
			PropertyRenameAndIgnoreSerializerContractResolver.NativeMethodInfoPtr_IsRenamed_Private_Boolean_Type_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, 100663582);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000E3F0 File Offset: 0x0000C5F0
		public PropertyRenameAndIgnoreSerializerContractResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000E3FC File Offset: 0x0000C5FC
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000E430 File Offset: 0x0000C630
		public unsafe Dictionary<string, HashSet<string>> _ignores
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyRenameAndIgnoreSerializerContractResolver.NativeFieldInfoPtr__ignores);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, HashSet<string>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyRenameAndIgnoreSerializerContractResolver.NativeFieldInfoPtr__ignores), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000E458 File Offset: 0x0000C658
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000E48C File Offset: 0x0000C68C
		public unsafe Dictionary<string, Dictionary<string, string>> _renames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyRenameAndIgnoreSerializerContractResolver.NativeFieldInfoPtr__renames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Dictionary<string, string>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyRenameAndIgnoreSerializerContractResolver.NativeFieldInfoPtr__renames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeFieldInfoPtr__ignores;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeFieldInfoPtr__renames;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_RenameProperty_Public_Void_Type_String_String_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_CreateProperty_Protected_Virtual_JsonProperty_MemberInfo_MemberSerialization_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_IsIgnored_Private_Boolean_Type_String_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_IsRenamed_Private_Boolean_Type_String_byref_String_0;

		// Token: 0x0200003F RID: 63
		[ObfuscatedName("NJsonSchema.Infrastructure.PropertyRenameAndIgnoreSerializerContractResolver/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique : Object
		{
			// Token: 0x060002A3 RID: 675 RVA: 0x0000E4B4 File Offset: 0x0000C6B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x0000E500 File Offset: 0x0000C700
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CreateProperty_b__5_0(Object i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeMethodInfoPtr__CreateProperty_b__5_0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002A5 RID: 677 RVA: 0x0000E568 File Offset: 0x0000C768
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CreateProperty_b__5_1(Object i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeMethodInfoPtr__CreateProperty_b__5_1_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002A6 RID: 678 RVA: 0x0000E5D0 File Offset: 0x0000C7D0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique()
			{
				Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr);
				PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr, "<>9");
				PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr, "<>9__5_0");
				PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr, "<>9__5_1");
				PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr, 100663584);
				PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeMethodInfoPtr__CreateProperty_b__5_0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr, 100663585);
				PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeMethodInfoPtr__CreateProperty_b__5_1_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>.NativeClassPtr, 100663586);
			}

			// Token: 0x060002A7 RID: 679 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000E674 File Offset: 0x0000C874
			// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000E69F File Offset: 0x0000C89F
			public unsafe static PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x060002AA RID: 682 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
			// (set) Token: 0x060002AB RID: 683 RVA: 0x0000E6DF File Offset: 0x0000C8DF
			public unsafe static Predicate<Object> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x060002AC RID: 684 RVA: 0x0000E6F4 File Offset: 0x0000C8F4
			// (set) Token: 0x060002AD RID: 685 RVA: 0x0000E71F File Offset: 0x0000C91F
			public unsafe static Predicate<Object> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PropertyRenameAndIgnoreSerializerContractResolver.ObjectCompilerGeneratedNPrivateSealedObPr1ObPr1ObUnique.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001C0 RID: 448
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040001C1 RID: 449
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x040001C2 RID: 450
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x040001C3 RID: 451
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001C4 RID: 452
			private static readonly IntPtr NativeMethodInfoPtr__CreateProperty_b__5_0_Internal_Boolean_Object_0;

			// Token: 0x040001C5 RID: 453
			private static readonly IntPtr NativeMethodInfoPtr__CreateProperty_b__5_1_Internal_Boolean_Object_0;
		}
	}
}
