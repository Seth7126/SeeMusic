using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000A1 RID: 161
	public class ReflectionObject : Object
	{
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x00028160 File Offset: 0x00026360
		public unsafe ObjectConstructor<Object> Creator
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr_get_Creator_Public_get_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x000281B8 File Offset: 0x000263B8
		public unsafe IDictionary<string, ReflectionMember> Members
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr_get_Members_Public_get_IDictionary_2_String_ReflectionMember_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, ReflectionMember>>(intPtr3) : null;
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00028210 File Offset: 0x00026410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886068, XrefRangeEnd = 886078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionObject(ObjectConstructor<Object> creator)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(creator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr__ctor_Private_Void_ObjectConstructor_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00028274 File Offset: 0x00026474
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 886082, RefRangeEnd = 886087, XrefRangeStart = 886078, XrefRangeEnd = 886082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetValue(Object target, string member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr_GetValue_Public_Object_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000282FC File Offset: 0x000264FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886091, RefRangeEnd = 886093, XrefRangeStart = 886087, XrefRangeEnd = 886091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(Object target, string member, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr_SetValue_Public_Void_Object_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00028388 File Offset: 0x00026588
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 886096, RefRangeEnd = 886100, XrefRangeStart = 886093, XrefRangeEnd = 886096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetType(string member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr_GetType_Public_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x000283F8 File Offset: 0x000265F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886101, RefRangeEnd = 886103, XrefRangeStart = 886100, XrefRangeEnd = 886101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReflectionObject Create(Type t, Il2CppStringArray memberNames = null)
		{
			if (memberNames == null)
			{
				memberNames = new Il2CppStringArray(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr_Create_Public_Static_ReflectionObject_Type_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReflectionObject>(intPtr3) : null;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00028484 File Offset: 0x00026684
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 886213, RefRangeEnd = 886216, XrefRangeStart = 886103, XrefRangeEnd = 886213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReflectionObject Create(Type t, MethodBase creator, Il2CppStringArray memberNames = null)
		{
			if (memberNames == null)
			{
				memberNames = new Il2CppStringArray(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(creator);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.NativeMethodInfoPtr_Create_Public_Static_ReflectionObject_Type_MethodBase_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReflectionObject>(intPtr3) : null;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00028527 File Offset: 0x00026727
		public static ReflectionObject Create(Type t, params string[] memberNames)
		{
			return ReflectionObject.Create(t, new Il2CppStringArray(memberNames));
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0002853B File Offset: 0x0002673B
		public static ReflectionObject Create(Type t, MethodBase creator, params string[] memberNames)
		{
			return ReflectionObject.Create(t, creator, new Il2CppStringArray(memberNames));
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00028554 File Offset: 0x00026754
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionObject()
		{
			Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "ReflectionObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr);
			ReflectionObject.NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, "<Creator>k__BackingField");
			ReflectionObject.NativeFieldInfoPtr_field_Private_IDictionary_2_String_ReflectionMember_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, "<Members>k__BackingField");
			ReflectionObject.NativeMethodInfoPtr_get_Creator_Public_get_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664192);
			ReflectionObject.NativeMethodInfoPtr_get_Members_Public_get_IDictionary_2_String_ReflectionMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664193);
			ReflectionObject.NativeMethodInfoPtr__ctor_Private_Void_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664194);
			ReflectionObject.NativeMethodInfoPtr_GetValue_Public_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664195);
			ReflectionObject.NativeMethodInfoPtr_SetValue_Public_Void_Object_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664196);
			ReflectionObject.NativeMethodInfoPtr_GetType_Public_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664197);
			ReflectionObject.NativeMethodInfoPtr_Create_Public_Static_ReflectionObject_Type_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664198);
			ReflectionObject.NativeMethodInfoPtr_Create_Public_Static_ReflectionObject_Type_MethodBase_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, 100664199);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ReflectionObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0002864C File Offset: 0x0002684C
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00028680 File Offset: 0x00026880
		public unsafe ObjectConstructor<Object> field_Private_ObjectConstructor_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000286A8 File Offset: 0x000268A8
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x000286DC File Offset: 0x000268DC
		public unsafe IDictionary<string, ReflectionMember> field_Private_IDictionary_2_String_ReflectionMember_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.NativeFieldInfoPtr_field_Private_IDictionary_2_String_ReflectionMember_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, ReflectionMember>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.NativeFieldInfoPtr_field_Private_IDictionary_2_String_ReflectionMember_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectConstructor_1_Object_0;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_ReflectionMember_0;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeMethodInfoPtr_get_Creator_Public_get_ObjectConstructor_1_Object_0;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeMethodInfoPtr_get_Members_Public_get_IDictionary_2_String_ReflectionMember_0;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_ObjectConstructor_1_Object_0;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Object_Object_String_0;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Void_Object_String_Object_0;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Public_Type_String_0;

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ReflectionObject_Type_Il2CppStringArray_0;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ReflectionObject_Type_MethodBase_Il2CppStringArray_0;

		// Token: 0x020000A2 RID: 162
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionObject/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique : Object
		{
			// Token: 0x06000745 RID: 1861 RVA: 0x00028704 File Offset: 0x00026904
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000746 RID: 1862 RVA: 0x00028750 File Offset: 0x00026950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _Create_b__0(Il2CppReferenceArray<Object> args)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique.NativeMethodInfoPtr__Create_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000747 RID: 1863 RVA: 0x000287C0 File Offset: 0x000269C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique()
			{
				Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique>.NativeClassPtr);
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique.NativeFieldInfoPtr_ctor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique>.NativeClassPtr, "ctor");
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique>.NativeClassPtr, 100664200);
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique.NativeMethodInfoPtr__Create_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique>.NativeClassPtr, 100664201);
			}

			// Token: 0x06000748 RID: 1864 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001FD RID: 509
			// (get) Token: 0x06000749 RID: 1865 RVA: 0x00028828 File Offset: 0x00026A28
			// (set) Token: 0x0600074A RID: 1866 RVA: 0x0002885C File Offset: 0x00026A5C
			public unsafe Func<Object> ctor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique.NativeFieldInfoPtr_ctor);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedFu1ObctUnique.NativeFieldInfoPtr_ctor), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005C1 RID: 1473
			private static readonly IntPtr NativeFieldInfoPtr_ctor;

			// Token: 0x040005C2 RID: 1474
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005C3 RID: 1475
			private static readonly IntPtr NativeMethodInfoPtr__Create_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0;
		}

		// Token: 0x020000A3 RID: 163
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionObject/<>c__DisplayClass11_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique : Object
		{
			// Token: 0x0600074B RID: 1867 RVA: 0x00028884 File Offset: 0x00026A84
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600074C RID: 1868 RVA: 0x000288D0 File Offset: 0x00026AD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886053, XrefRangeEnd = 886059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _Create_b__1(Object target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique.NativeMethodInfoPtr__Create_b__1_Internal_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600074D RID: 1869 RVA: 0x00028940 File Offset: 0x00026B40
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique()
			{
				Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, "<>c__DisplayClass11_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique>.NativeClassPtr);
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique.NativeFieldInfoPtr_call = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique>.NativeClassPtr, "call");
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique>.NativeClassPtr, 100664202);
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique.NativeMethodInfoPtr__Create_b__1_Internal_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique>.NativeClassPtr, 100664203);
			}

			// Token: 0x0600074E RID: 1870 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001FE RID: 510
			// (get) Token: 0x0600074F RID: 1871 RVA: 0x000289A8 File Offset: 0x00026BA8
			// (set) Token: 0x06000750 RID: 1872 RVA: 0x000289DC File Offset: 0x00026BDC
			public unsafe MethodCall<Object, Object> call
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique.NativeFieldInfoPtr_call);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaObObUnique.NativeFieldInfoPtr_call), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005C4 RID: 1476
			private static readonly IntPtr NativeFieldInfoPtr_call;

			// Token: 0x040005C5 RID: 1477
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005C6 RID: 1478
			private static readonly IntPtr NativeMethodInfoPtr__Create_b__1_Internal_Object_Object_0;
		}

		// Token: 0x020000A4 RID: 164
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionObject/<>c__DisplayClass11_2")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique : Object
		{
			// Token: 0x06000751 RID: 1873 RVA: 0x00028A04 File Offset: 0x00026C04
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000752 RID: 1874 RVA: 0x00028A50 File Offset: 0x00026C50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886059, XrefRangeEnd = 886068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Create_b__2(Object target, Object arg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique.NativeMethodInfoPtr__Create_b__2_Internal_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000753 RID: 1875 RVA: 0x00028AC4 File Offset: 0x00026CC4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique()
			{
				Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionObject>.NativeClassPtr, "<>c__DisplayClass11_2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique>.NativeClassPtr);
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique.NativeFieldInfoPtr_call = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique>.NativeClassPtr, "call");
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique>.NativeClassPtr, 100664204);
				ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique.NativeMethodInfoPtr__Create_b__2_Internal_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique>.NativeClassPtr, 100664205);
			}

			// Token: 0x06000754 RID: 1876 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001FF RID: 511
			// (get) Token: 0x06000755 RID: 1877 RVA: 0x00028B2C File Offset: 0x00026D2C
			// (set) Token: 0x06000756 RID: 1878 RVA: 0x00028B60 File Offset: 0x00026D60
			public unsafe MethodCall<Object, Object> call
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique.NativeFieldInfoPtr_call);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionObject.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObVotaVoarObUnique.NativeFieldInfoPtr_call), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005C7 RID: 1479
			private static readonly IntPtr NativeFieldInfoPtr_call;

			// Token: 0x040005C8 RID: 1480
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005C9 RID: 1481
			private static readonly IntPtr NativeMethodInfoPtr__Create_b__2_Internal_Void_Object_Object_0;
		}
	}
}
