using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;

namespace Namotion.Reflection
{
	// Token: 0x0200001A RID: 26
	public static class ContextualTypeExtensions : Object
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x0000647C File Offset: 0x0000467C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1144210, RefRangeEnd = 1144220, XrefRangeStart = 1144182, XrefRangeEnd = 1144210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextualType ToContextualType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualType_Public_Static_ContextualType_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000064DC File Offset: 0x000046DC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1144247, RefRangeEnd = 1144253, XrefRangeStart = 1144220, XrefRangeEnd = 1144247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CachedType ToCachedType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.NativeMethodInfoPtr_ToCachedType_Public_Static_CachedType_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CachedType>(intPtr3) : null;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000653C File Offset: 0x0000473C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144259, RefRangeEnd = 1144260, XrefRangeStart = 1144253, XrefRangeEnd = 1144259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ContextualPropertyInfo> GetContextualProperties(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.NativeMethodInfoPtr_GetContextualProperties_Public_Static_Il2CppReferenceArray_1_ContextualPropertyInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualPropertyInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000659C File Offset: 0x0000479C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144260, XrefRangeEnd = 1144264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextualType ToContextualType(this Type type, IEnumerable<Attribute> attributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualType_Public_Static_ContextualType_Type_IEnumerable_1_Attribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006614 File Offset: 0x00004814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144291, RefRangeEnd = 1144292, XrefRangeStart = 1144264, XrefRangeEnd = 1144291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextualPropertyInfo ToContextualProperty(this PropertyInfo propertyInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualProperty_Public_Static_ContextualPropertyInfo_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualPropertyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006674 File Offset: 0x00004874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144319, RefRangeEnd = 1144320, XrefRangeStart = 1144292, XrefRangeEnd = 1144319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextualFieldInfo ToContextualField(this FieldInfo fieldInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualField_Public_Static_ContextualFieldInfo_FieldInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualFieldInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000066D4 File Offset: 0x000048D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144338, RefRangeEnd = 1144339, XrefRangeStart = 1144320, XrefRangeEnd = 1144338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextualAccessorInfo ToContextualAccessor(this MemberInfo memberInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualAccessor_Public_Static_ContextualAccessorInfo_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualAccessorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006734 File Offset: 0x00004934
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualTypeExtensions()
		{
			Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ContextualTypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr);
			ContextualTypeExtensions.NativeFieldInfoPtr_Cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, "Cache");
			ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualType_Public_Static_ContextualType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, 100663397);
			ContextualTypeExtensions.NativeMethodInfoPtr_ToCachedType_Public_Static_CachedType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, 100663398);
			ContextualTypeExtensions.NativeMethodInfoPtr_GetContextualProperties_Public_Static_Il2CppReferenceArray_1_ContextualPropertyInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, 100663399);
			ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualType_Public_Static_ContextualType_Type_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, 100663400);
			ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualProperty_Public_Static_ContextualPropertyInfo_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, 100663401);
			ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualField_Public_Static_ContextualFieldInfo_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, 100663402);
			ContextualTypeExtensions.NativeMethodInfoPtr_ToContextualAccessor_Public_Static_ContextualAccessorInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, 100663403);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002BBC File Offset: 0x00000DBC
		public ContextualTypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006804 File Offset: 0x00004A04
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000682F File Offset: 0x00004A2F
		public unsafe static ConcurrentDictionary<ContextualTypeExtensions.CacheKey, Object> Cache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContextualTypeExtensions.NativeFieldInfoPtr_Cache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<ContextualTypeExtensions.CacheKey, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContextualTypeExtensions.NativeFieldInfoPtr_Cache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeFieldInfoPtr_Cache;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_ToContextualType_Public_Static_ContextualType_Type_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_ToCachedType_Public_Static_CachedType_Type_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_GetContextualProperties_Public_Static_Il2CppReferenceArray_1_ContextualPropertyInfo_Type_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_ToContextualType_Public_Static_ContextualType_Type_IEnumerable_1_Attribute_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_ToContextualProperty_Public_Static_ContextualPropertyInfo_PropertyInfo_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_ToContextualField_Public_Static_ContextualFieldInfo_FieldInfo_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_ToContextualAccessor_Public_Static_ContextualAccessorInfo_MemberInfo_0;

		// Token: 0x0200001B RID: 27
		public sealed class CacheKey : ValueType
		{
			// Token: 0x060000F1 RID: 241 RVA: 0x00006844 File Offset: 0x00004A44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144095, XrefRangeEnd = 1144100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CacheKey(string Prefix, string Key1, string Key2 = null, string Key3 = null, string Key4 = null)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(Prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(Key1);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(Key2);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(Key3);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(Key4);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000690C File Offset: 0x00004B0C
			public unsafe string Prefix
			{
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000695C File Offset: 0x00004B5C
			public unsafe string Key1
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key1_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060000F4 RID: 244 RVA: 0x000069AC File Offset: 0x00004BAC
			public unsafe string Key2
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key2_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060000F5 RID: 245 RVA: 0x000069FC File Offset: 0x00004BFC
			public unsafe string Key3
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key3_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060000F6 RID: 246 RVA: 0x00006A4C File Offset: 0x00004C4C
			public unsafe string Key4
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key4_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060000F7 RID: 247 RVA: 0x00006A9C File Offset: 0x00004C9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144100, XrefRangeEnd = 1144114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060000F8 RID: 248 RVA: 0x00006AEC File Offset: 0x00004CEC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1144134, RefRangeEnd = 1144135, XrefRangeStart = 1144114, XrefRangeEnd = 1144134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool PrintMembers(StringBuilder builder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_PrintMembers_Private_Boolean_StringBuilder_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000F9 RID: 249 RVA: 0x00006B58 File Offset: 0x00004D58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144135, XrefRangeEnd = 1144146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000FA RID: 250 RVA: 0x00006BB0 File Offset: 0x00004DB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144146, XrefRangeEnd = 1144150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000FB RID: 251 RVA: 0x00006C1C File Offset: 0x00004E1C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1144161, RefRangeEnd = 1144162, XrefRangeStart = 1144150, XrefRangeEnd = 1144161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(ContextualTypeExtensions.CacheKey other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CacheKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000FC RID: 252 RVA: 0x00006C90 File Offset: 0x00004E90
			// Note: this type is marked as 'beforefieldinit'.
			static CacheKey()
			{
				Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, "CacheKey");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr);
				ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, "<Prefix>k__BackingField");
				ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, "<Key1>k__BackingField");
				ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, "<Key2>k__BackingField");
				ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, "<Key3>k__BackingField");
				ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, "<Key4>k__BackingField");
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663405);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663406);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key1_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663407);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key2_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663408);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key3_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663409);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_get_Key4_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663410);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663411);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_PrintMembers_Private_Boolean_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663412);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663413);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663414);
				ContextualTypeExtensions.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CacheKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr, 100663415);
			}

			// Token: 0x060000FD RID: 253 RVA: 0x00006DFB File Offset: 0x00004FFB
			public CacheKey(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000FE RID: 254 RVA: 0x00006E04 File Offset: 0x00005004
			public CacheKey()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualTypeExtensions.CacheKey>.NativeClassPtr))
			{
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060000FF RID: 255 RVA: 0x00006E18 File Offset: 0x00005018
			// (set) Token: 0x06000100 RID: 256 RVA: 0x00006E41 File Offset: 0x00005041
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000101 RID: 257 RVA: 0x00006E68 File Offset: 0x00005068
			// (set) Token: 0x06000102 RID: 258 RVA: 0x00006E91 File Offset: 0x00005091
			public unsafe string field_Private_String_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_1);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000103 RID: 259 RVA: 0x00006EB8 File Offset: 0x000050B8
			// (set) Token: 0x06000104 RID: 260 RVA: 0x00006EE1 File Offset: 0x000050E1
			public unsafe string field_Private_String_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000105 RID: 261 RVA: 0x00006F08 File Offset: 0x00005108
			// (set) Token: 0x06000106 RID: 262 RVA: 0x00006F31 File Offset: 0x00005131
			public unsafe string field_Private_String_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_3);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000107 RID: 263 RVA: 0x00006F58 File Offset: 0x00005158
			// (set) Token: 0x06000108 RID: 264 RVA: 0x00006F81 File Offset: 0x00005181
			public unsafe string field_Private_String_4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_4);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.CacheKey.NativeFieldInfoPtr_field_Private_String_4), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400009E RID: 158
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x0400009F RID: 159
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

			// Token: 0x040000A0 RID: 160
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

			// Token: 0x040000A1 RID: 161
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

			// Token: 0x040000A2 RID: 162
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_4;

			// Token: 0x040000A3 RID: 163
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_0;

			// Token: 0x040000A4 RID: 164
			private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

			// Token: 0x040000A5 RID: 165
			private static readonly IntPtr NativeMethodInfoPtr_get_Key1_Public_get_String_0;

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeMethodInfoPtr_get_Key2_Public_get_String_0;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeMethodInfoPtr_get_Key3_Public_get_String_0;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeMethodInfoPtr_get_Key4_Public_get_String_0;

			// Token: 0x040000A9 RID: 169
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeMethodInfoPtr_PrintMembers_Private_Boolean_StringBuilder_0;

			// Token: 0x040000AB RID: 171
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x040000AD RID: 173
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CacheKey_0;
		}

		// Token: 0x0200001C RID: 28
		[ObfuscatedName("Namotion.Reflection.ContextualTypeExtensions/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrprUnique : Object
		{
			// Token: 0x06000109 RID: 265 RVA: 0x00006FA8 File Offset: 0x000051A8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010A RID: 266 RVA: 0x00006FF4 File Offset: 0x000051F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144162, XrefRangeEnd = 1144166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _ToContextualProperty_b__0(ContextualTypeExtensions.CacheKey k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__ToContextualProperty_b__0_Internal_Object_CacheKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600010B RID: 267 RVA: 0x00007068 File Offset: 0x00005268
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrprUnique()
			{
				Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeFieldInfoPtr_propertyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr, "propertyInfo");
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr, 100663416);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__ToContextualProperty_b__0_Internal_Object_CacheKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr, 100663417);
			}

			// Token: 0x0600010C RID: 268 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedPrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x0600010D RID: 269 RVA: 0x000070D0 File Offset: 0x000052D0
			// (set) Token: 0x0600010E RID: 270 RVA: 0x00007104 File Offset: 0x00005304
			public unsafe PropertyInfo propertyInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeFieldInfoPtr_propertyInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeFieldInfoPtr_propertyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000AE RID: 174
			private static readonly IntPtr NativeFieldInfoPtr_propertyInfo;

			// Token: 0x040000AF RID: 175
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000B0 RID: 176
			private static readonly IntPtr NativeMethodInfoPtr__ToContextualProperty_b__0_Internal_Object_CacheKey_0;
		}

		// Token: 0x0200001D RID: 29
		[ObfuscatedName("Namotion.Reflection.ContextualTypeExtensions/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFifiUnique : Object
		{
			// Token: 0x0600010F RID: 271 RVA: 0x0000712C File Offset: 0x0000532C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFifiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000110 RID: 272 RVA: 0x00007178 File Offset: 0x00005378
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144166, XrefRangeEnd = 1144170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _ToContextualField_b__0(ContextualTypeExtensions.CacheKey k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique.NativeMethodInfoPtr__ToContextualField_b__0_Internal_Object_CacheKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000111 RID: 273 RVA: 0x000071EC File Offset: 0x000053EC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFifiUnique()
			{
				Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique>.NativeClassPtr);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique.NativeFieldInfoPtr_fieldInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique>.NativeClassPtr, "fieldInfo");
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique>.NativeClassPtr, 100663418);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique.NativeMethodInfoPtr__ToContextualField_b__0_Internal_Object_CacheKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique>.NativeClassPtr, 100663419);
			}

			// Token: 0x06000112 RID: 274 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedFifiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x06000113 RID: 275 RVA: 0x00007254 File Offset: 0x00005454
			// (set) Token: 0x06000114 RID: 276 RVA: 0x00007288 File Offset: 0x00005488
			public unsafe FieldInfo fieldInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique.NativeFieldInfoPtr_fieldInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedFifiUnique.NativeFieldInfoPtr_fieldInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000B1 RID: 177
			private static readonly IntPtr NativeFieldInfoPtr_fieldInfo;

			// Token: 0x040000B2 RID: 178
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000B3 RID: 179
			private static readonly IntPtr NativeMethodInfoPtr__ToContextualField_b__0_Internal_Object_CacheKey_0;
		}

		// Token: 0x0200001E RID: 30
		[ObfuscatedName("Namotion.Reflection.ContextualTypeExtensions/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0 : Object
		{
			// Token: 0x06000115 RID: 277 RVA: 0x000072B0 File Offset: 0x000054B0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000116 RID: 278 RVA: 0x000072FC File Offset: 0x000054FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144170, XrefRangeEnd = 1144177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _ToContextualType_b__0(ContextualTypeExtensions.CacheKey k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0.NativeMethodInfoPtr__ToContextualType_b__0_Internal_Object_CacheKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000117 RID: 279 RVA: 0x00007370 File Offset: 0x00005570
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0()
			{
				Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0>.NativeClassPtr);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0>.NativeClassPtr, "type");
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0>.NativeClassPtr, 100663420);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0.NativeMethodInfoPtr__ToContextualType_b__0_Internal_Object_CacheKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0>.NativeClassPtr, 100663421);
			}

			// Token: 0x06000118 RID: 280 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x06000119 RID: 281 RVA: 0x000073D8 File Offset: 0x000055D8
			// (set) Token: 0x0600011A RID: 282 RVA: 0x0000740C File Offset: 0x0000560C
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa0.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000B4 RID: 180
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040000B5 RID: 181
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000B6 RID: 182
			private static readonly IntPtr NativeMethodInfoPtr__ToContextualType_b__0_Internal_Object_CacheKey_0;
		}

		// Token: 0x0200001F RID: 31
		[ObfuscatedName("Namotion.Reflection.ContextualTypeExtensions/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1 : Object
		{
			// Token: 0x0600011B RID: 283 RVA: 0x00007434 File Offset: 0x00005634
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600011C RID: 284 RVA: 0x00007480 File Offset: 0x00005680
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144177, XrefRangeEnd = 1144182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _ToCachedType_b__0(ContextualTypeExtensions.CacheKey k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1.NativeMethodInfoPtr__ToCachedType_b__0_Internal_Object_CacheKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600011D RID: 285 RVA: 0x000074F4 File Offset: 0x000056F4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1()
			{
				Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextualTypeExtensions>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1>.NativeClassPtr);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1>.NativeClassPtr, "type");
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1>.NativeClassPtr, 100663422);
				ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1.NativeMethodInfoPtr__ToCachedType_b__0_Internal_Object_CacheKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1>.NativeClassPtr, 100663423);
			}

			// Token: 0x0600011E RID: 286 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x0600011F RID: 287 RVA: 0x0000755C File Offset: 0x0000575C
			// (set) Token: 0x06000120 RID: 288 RVA: 0x00007590 File Offset: 0x00005790
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualTypeExtensions.ObjectCompilerGeneratedNPrivateSealedTytyVoObkCa1.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000B7 RID: 183
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040000B8 RID: 184
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000B9 RID: 185
			private static readonly IntPtr NativeMethodInfoPtr__ToCachedType_b__0_Internal_Object_CacheKey_0;
		}
	}
}
