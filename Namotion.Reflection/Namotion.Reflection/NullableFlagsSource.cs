using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;

namespace Namotion.Reflection
{
	// Token: 0x02000021 RID: 33
	public sealed class NullableFlagsSource : ValueType
	{
		// Token: 0x06000121 RID: 289 RVA: 0x000075B8 File Offset: 0x000057B8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1144417, RefRangeEnd = 1144429, XrefRangeStart = 1144383, XrefRangeEnd = 1144417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NullableFlagsSource Create(Type type, Assembly assembly = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.NativeMethodInfoPtr_Create_Public_Static_NullableFlagsSource_Type_Assembly_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NullableFlagsSource(intPtr);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00007624 File Offset: 0x00005824
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1144436, RefRangeEnd = 1144438, XrefRangeStart = 1144429, XrefRangeEnd = 1144436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NullableFlagsSource Create(MemberInfo member)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.NativeMethodInfoPtr_Create_Public_Static_NullableFlagsSource_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NullableFlagsSource(intPtr);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00007678 File Offset: 0x00005878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144438, XrefRangeEnd = 1144450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableFlagsSource(Type type, Assembly assembly)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.NativeMethodInfoPtr__ctor_Private_Void_Type_Assembly_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000076F8 File Offset: 0x000058F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144450, XrefRangeEnd = 1144457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableFlagsSource(MemberInfo memberInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.NativeMethodInfoPtr__ctor_Private_Void_MemberInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00007760 File Offset: 0x00005960
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1144478, RefRangeEnd = 1144484, XrefRangeStart = 1144457, XrefRangeEnd = 1144478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetNullableFlags<T>(T provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = provider;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref provider;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.MethodInfoStoreGeneric_GetNullableFlags_Private_Static_Il2CppStructArray_1_Byte_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr4) : null;
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000077FC File Offset: 0x000059FC
		// Note: this type is marked as 'beforefieldinit'.
		static NullableFlagsSource()
		{
			Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "NullableFlagsSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr);
			NullableFlagsSource.NativeFieldInfoPtr__nullableCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, "_nullableCache");
			NullableFlagsSource.NativeFieldInfoPtr_NullableFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, "NullableFlags");
			NullableFlagsSource.NativeMethodInfoPtr_Create_Public_Static_NullableFlagsSource_Type_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, 100663424);
			NullableFlagsSource.NativeMethodInfoPtr_Create_Public_Static_NullableFlagsSource_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, 100663425);
			NullableFlagsSource.NativeMethodInfoPtr__ctor_Private_Void_Type_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, 100663426);
			NullableFlagsSource.NativeMethodInfoPtr__ctor_Private_Void_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, 100663427);
			NullableFlagsSource.NativeMethodInfoPtr_GetNullableFlags_Private_Static_Il2CppStructArray_1_Byte_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, 100663428);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006DFB File Offset: 0x00004FFB
		public NullableFlagsSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000078B8 File Offset: 0x00005AB8
		public NullableFlagsSource()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr))
		{
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000078CC File Offset: 0x00005ACC
		// (set) Token: 0x0600012A RID: 298 RVA: 0x000078F7 File Offset: 0x00005AF7
		public unsafe static Dictionary<NullableFlagsSource.CacheKey, NullableFlagsSource> _nullableCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullableFlagsSource.NativeFieldInfoPtr__nullableCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<NullableFlagsSource.CacheKey, NullableFlagsSource>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullableFlagsSource.NativeFieldInfoPtr__nullableCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000790C File Offset: 0x00005B0C
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00007940 File Offset: 0x00005B40
		public unsafe Il2CppStructArray<byte> NullableFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableFlagsSource.NativeFieldInfoPtr_NullableFlags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableFlagsSource.NativeFieldInfoPtr_NullableFlags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr__nullableCache;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr_NullableFlags;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_NullableFlagsSource_Type_Assembly_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_NullableFlagsSource_MemberInfo_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Type_Assembly_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_MemberInfo_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_GetNullableFlags_Private_Static_Il2CppStructArray_1_Byte_T_0;

		// Token: 0x02000022 RID: 34
		public sealed class CacheKey : ValueType
		{
			// Token: 0x0600012D RID: 301 RVA: 0x00007968 File Offset: 0x00005B68
			[CallerCount(141)]
			[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CacheKey(Type Type, Assembly Assembly)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(Type);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(Assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr__ctor_Public_Void_Type_Assembly_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600012E RID: 302 RVA: 0x000079E8 File Offset: 0x00005BE8
			public unsafe Type Type
			{
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr_get_Type_Public_get_Type_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600012F RID: 303 RVA: 0x00007A44 File Offset: 0x00005C44
			public unsafe Assembly Assembly
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr_get_Assembly_Public_get_Assembly_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
				}
			}

			// Token: 0x06000130 RID: 304 RVA: 0x00007AA0 File Offset: 0x00005CA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144339, XrefRangeEnd = 1144360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000131 RID: 305 RVA: 0x00007AF0 File Offset: 0x00005CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144360, XrefRangeEnd = 1144368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool PrintMembers(StringBuilder builder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr_PrintMembers_Private_Boolean_StringBuilder_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000132 RID: 306 RVA: 0x00007B5C File Offset: 0x00005D5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144368, XrefRangeEnd = 1144374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000133 RID: 307 RVA: 0x00007BB4 File Offset: 0x00005DB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144374, XrefRangeEnd = 1144378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000134 RID: 308 RVA: 0x00007C20 File Offset: 0x00005E20
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1144382, RefRangeEnd = 1144383, XrefRangeStart = 1144378, XrefRangeEnd = 1144382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(NullableFlagsSource.CacheKey other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFlagsSource.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CacheKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000135 RID: 309 RVA: 0x00007C94 File Offset: 0x00005E94
			// Note: this type is marked as 'beforefieldinit'.
			static CacheKey()
			{
				Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr, "CacheKey");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr);
				NullableFlagsSource.CacheKey.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, "<Type>k__BackingField");
				NullableFlagsSource.CacheKey.NativeFieldInfoPtr_field_Private_Assembly_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, "<Assembly>k__BackingField");
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr__ctor_Public_Void_Type_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663430);
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr_get_Type_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663431);
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr_get_Assembly_Public_get_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663432);
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663433);
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr_PrintMembers_Private_Boolean_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663434);
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663435);
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663436);
				NullableFlagsSource.CacheKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CacheKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr, 100663437);
			}

			// Token: 0x06000136 RID: 310 RVA: 0x00006DFB File Offset: 0x00004FFB
			public CacheKey(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000137 RID: 311 RVA: 0x00007D87 File Offset: 0x00005F87
			public CacheKey()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableFlagsSource.CacheKey>.NativeClassPtr))
			{
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000138 RID: 312 RVA: 0x00007D9C File Offset: 0x00005F9C
			// (set) Token: 0x06000139 RID: 313 RVA: 0x00007DD0 File Offset: 0x00005FD0
			public unsafe Type field_Private_Type_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableFlagsSource.CacheKey.NativeFieldInfoPtr_field_Private_Type_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableFlagsSource.CacheKey.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x0600013A RID: 314 RVA: 0x00007DF8 File Offset: 0x00005FF8
			// (set) Token: 0x0600013B RID: 315 RVA: 0x00007E2C File Offset: 0x0000602C
			public unsafe Assembly field_Private_Assembly_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableFlagsSource.CacheKey.NativeFieldInfoPtr_field_Private_Assembly_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableFlagsSource.CacheKey.NativeFieldInfoPtr_field_Private_Assembly_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Assembly_0;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_Assembly_0;

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_Type_0;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeMethodInfoPtr_get_Assembly_Public_get_Assembly_0;

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeMethodInfoPtr_PrintMembers_Private_Boolean_StringBuilder_0;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CacheKey_0;
		}

		// Token: 0x02000023 RID: 35
		private sealed class MethodInfoStoreGeneric_GetNullableFlags_Private_Static_Il2CppStructArray_1_Byte_T_0<T>
		{
			// Token: 0x040000CF RID: 207
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(NullableFlagsSource.NativeMethodInfoPtr_GetNullableFlags_Private_Static_Il2CppStructArray_1_Byte_T_0, Il2CppClassPointerStore<NullableFlagsSource>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
