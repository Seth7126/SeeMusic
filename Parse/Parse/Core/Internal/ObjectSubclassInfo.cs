using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Parse.Core.Internal
{
	// Token: 0x02000135 RID: 309
	public class ObjectSubclassInfo : Object
	{
		// Token: 0x06000B69 RID: 2921 RVA: 0x0003BD1C File Offset: 0x00039F1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1026638, RefRangeEnd = 1026639, XrefRangeStart = 1026544, XrefRangeEnd = 1026638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectSubclassInfo(Type type, ConstructorInfo constructor)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr__ctor_Public_Void_Type_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0003BD98 File Offset: 0x00039F98
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x0003BDF0 File Offset: 0x00039FF0
		public unsafe TypeInfo TypeInfo
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_get_TypeInfo_Public_get_TypeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeInfo>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_set_TypeInfo_Private_set_Void_TypeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x0003BE4C File Offset: 0x0003A04C
		public unsafe string ClassName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_set_ClassName_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0003BEA8 File Offset: 0x0003A0A8
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x0003BF00 File Offset: 0x0003A100
		public unsafe IDictionary<string, string> PropertyMappings
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_get_PropertyMappings_Public_get_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_set_PropertyMappings_Private_set_Void_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0003BF5C File Offset: 0x0003A15C
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x0003BFB4 File Offset: 0x0003A1B4
		public unsafe ConstructorInfo Constructor
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_get_Constructor_Private_get_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_set_Constructor_Private_set_Void_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0003C010 File Offset: 0x0003A210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026639, XrefRangeEnd = 1026642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseObject Instantiate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_Instantiate_Public_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0003C068 File Offset: 0x0003A268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026642, XrefRangeEnd = 1026645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetClassName(TypeInfo type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.NativeMethodInfoPtr_GetClassName_Internal_Static_String_TypeInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0003C0BC File Offset: 0x0003A2BC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectSubclassInfo()
		{
			Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ObjectSubclassInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr);
			ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_TypeInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, "<TypeInfo>k__BackingField");
			ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, "<ClassName>k__BackingField");
			ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, "<PropertyMappings>k__BackingField");
			ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_ConstructorInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, "<Constructor>k__BackingField");
			ObjectSubclassInfo.NativeMethodInfoPtr__ctor_Public_Void_Type_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664669);
			ObjectSubclassInfo.NativeMethodInfoPtr_get_TypeInfo_Public_get_TypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664670);
			ObjectSubclassInfo.NativeMethodInfoPtr_set_TypeInfo_Private_set_Void_TypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664671);
			ObjectSubclassInfo.NativeMethodInfoPtr_set_ClassName_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664672);
			ObjectSubclassInfo.NativeMethodInfoPtr_get_PropertyMappings_Public_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664673);
			ObjectSubclassInfo.NativeMethodInfoPtr_set_PropertyMappings_Private_set_Void_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664674);
			ObjectSubclassInfo.NativeMethodInfoPtr_get_Constructor_Private_get_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664675);
			ObjectSubclassInfo.NativeMethodInfoPtr_set_Constructor_Private_set_Void_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664676);
			ObjectSubclassInfo.NativeMethodInfoPtr_Instantiate_Public_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664677);
			ObjectSubclassInfo.NativeMethodInfoPtr_GetClassName_Internal_Static_String_TypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, 100664678);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x00002409 File Offset: 0x00000609
		public ObjectSubclassInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0003C204 File Offset: 0x0003A404
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x0003C238 File Offset: 0x0003A438
		public unsafe TypeInfo field_Private_TypeInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_TypeInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_TypeInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0003C260 File Offset: 0x0003A460
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0003C289 File Offset: 0x0003A489
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0003C2B0 File Offset: 0x0003A4B0
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0003C2E4 File Offset: 0x0003A4E4
		public unsafe IDictionary<string, string> field_Private_IDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0003C30C File Offset: 0x0003A50C
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x0003C340 File Offset: 0x0003A540
		public unsafe ConstructorInfo field_Private_ConstructorInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_ConstructorInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassInfo.NativeFieldInfoPtr_field_Private_ConstructorInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007B9 RID: 1977
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeInfo_0;

		// Token: 0x040007BA RID: 1978
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040007BB RID: 1979
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0;

		// Token: 0x040007BC RID: 1980
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ConstructorInfo_0;

		// Token: 0x040007BD RID: 1981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_ConstructorInfo_0;

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeInfo_Public_get_TypeInfo_0;

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeInfo_Private_set_Void_TypeInfo_0;

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeMethodInfoPtr_set_ClassName_Private_set_Void_String_0;

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyMappings_Public_get_IDictionary_2_String_String_0;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyMappings_Private_set_Void_IDictionary_2_String_String_0;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeMethodInfoPtr_get_Constructor_Private_get_ConstructorInfo_0;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr_set_Constructor_Private_set_Void_ConstructorInfo_0;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_Instantiate_Public_ParseObject_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr_GetClassName_Internal_Static_String_TypeInfo_0;

		// Token: 0x02000136 RID: 310
		[ObfuscatedName("Parse.Core.Internal.ObjectSubclassInfo/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique : Object
		{
			// Token: 0x06000B7D RID: 2941 RVA: 0x0003C368 File Offset: 0x0003A568
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B7E RID: 2942 RVA: 0x0003C3B4 File Offset: 0x0003A5B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026528, XrefRangeEnd = 1026534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Tuple<PropertyInfo, ParseFieldNameAttribute> __ctor_b__0_0(PropertyInfo prop)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_0_Internal_Tuple_2_PropertyInfo_ParseFieldNameAttribute_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tuple<PropertyInfo, ParseFieldNameAttribute>>(intPtr3) : null;
				}
			}

			// Token: 0x06000B7F RID: 2943 RVA: 0x0003C424 File Offset: 0x0003A624
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026534, XrefRangeEnd = 1026535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0_1(Tuple<PropertyInfo, ParseFieldNameAttribute> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_1_Internal_Boolean_Tuple_2_PropertyInfo_ParseFieldNameAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B80 RID: 2944 RVA: 0x0003C48C File Offset: 0x0003A68C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026535, XrefRangeEnd = 1026541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Tuple<PropertyInfo, string> __ctor_b__0_2(Tuple<PropertyInfo, ParseFieldNameAttribute> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_2_Internal_Tuple_2_PropertyInfo_String_Tuple_2_PropertyInfo_ParseFieldNameAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tuple<PropertyInfo, string>>(intPtr3) : null;
				}
			}

			// Token: 0x06000B81 RID: 2945 RVA: 0x0003C4FC File Offset: 0x0003A6FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026541, XrefRangeEnd = 1026543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__0_3(Tuple<PropertyInfo, string> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_3_Internal_String_Tuple_2_PropertyInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B82 RID: 2946 RVA: 0x0003C560 File Offset: 0x0003A760
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026543, XrefRangeEnd = 1026544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__0_4(Tuple<PropertyInfo, string> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_4_Internal_String_Tuple_2_PropertyInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B83 RID: 2947 RVA: 0x0003C5C4 File Offset: 0x0003A7C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique()
			{
				Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectSubclassInfo>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr);
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, "<>9");
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, "<>9__0_0");
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, "<>9__0_1");
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, "<>9__0_2");
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, "<>9__0_3");
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, "<>9__0_4");
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, 100664680);
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_0_Internal_Tuple_2_PropertyInfo_ParseFieldNameAttribute_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, 100664681);
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_1_Internal_Boolean_Tuple_2_PropertyInfo_ParseFieldNameAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, 100664682);
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_2_Internal_Tuple_2_PropertyInfo_String_Tuple_2_PropertyInfo_ParseFieldNameAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, 100664683);
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_3_Internal_String_Tuple_2_PropertyInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, 100664684);
				ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeMethodInfoPtr___ctor_b__0_4_Internal_String_Tuple_2_PropertyInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>.NativeClassPtr, 100664685);
			}

			// Token: 0x06000B84 RID: 2948 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000313 RID: 787
			// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0003C6E0 File Offset: 0x0003A8E0
			// (set) Token: 0x06000B86 RID: 2950 RVA: 0x0003C70B File Offset: 0x0003A90B
			public unsafe static ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000314 RID: 788
			// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0003C720 File Offset: 0x0003A920
			// (set) Token: 0x06000B88 RID: 2952 RVA: 0x0003C74B File Offset: 0x0003A94B
			public unsafe static Func<PropertyInfo, Tuple<PropertyInfo, ParseFieldNameAttribute>> __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PropertyInfo, Tuple<PropertyInfo, ParseFieldNameAttribute>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000315 RID: 789
			// (get) Token: 0x06000B89 RID: 2953 RVA: 0x0003C760 File Offset: 0x0003A960
			// (set) Token: 0x06000B8A RID: 2954 RVA: 0x0003C78B File Offset: 0x0003A98B
			public unsafe static Func<Tuple<PropertyInfo, ParseFieldNameAttribute>, bool> __9__0_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Tuple<PropertyInfo, ParseFieldNameAttribute>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000316 RID: 790
			// (get) Token: 0x06000B8B RID: 2955 RVA: 0x0003C7A0 File Offset: 0x0003A9A0
			// (set) Token: 0x06000B8C RID: 2956 RVA: 0x0003C7CB File Offset: 0x0003A9CB
			public unsafe static Func<Tuple<PropertyInfo, ParseFieldNameAttribute>, Tuple<PropertyInfo, string>> __9__0_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Tuple<PropertyInfo, ParseFieldNameAttribute>, Tuple<PropertyInfo, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000317 RID: 791
			// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0003C7E0 File Offset: 0x0003A9E0
			// (set) Token: 0x06000B8E RID: 2958 RVA: 0x0003C80B File Offset: 0x0003AA0B
			public unsafe static Func<Tuple<PropertyInfo, string>, string> __9__0_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Tuple<PropertyInfo, string>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000318 RID: 792
			// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0003C820 File Offset: 0x0003AA20
			// (set) Token: 0x06000B90 RID: 2960 RVA: 0x0003C84B File Offset: 0x0003AA4B
			public unsafe static Func<Tuple<PropertyInfo, string>, string> __9__0_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Tuple<PropertyInfo, string>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectSubclassInfo.ObjectCompilerGeneratedNPrivateSealedObFu2PrTuPa2PrBoFuUnique.NativeFieldInfoPtr___9__0_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007C7 RID: 1991
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040007C8 RID: 1992
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x040007C9 RID: 1993
			private static readonly IntPtr NativeFieldInfoPtr___9__0_1;

			// Token: 0x040007CA RID: 1994
			private static readonly IntPtr NativeFieldInfoPtr___9__0_2;

			// Token: 0x040007CB RID: 1995
			private static readonly IntPtr NativeFieldInfoPtr___9__0_3;

			// Token: 0x040007CC RID: 1996
			private static readonly IntPtr NativeFieldInfoPtr___9__0_4;

			// Token: 0x040007CD RID: 1997
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040007CE RID: 1998
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_0_Internal_Tuple_2_PropertyInfo_ParseFieldNameAttribute_PropertyInfo_0;

			// Token: 0x040007CF RID: 1999
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_1_Internal_Boolean_Tuple_2_PropertyInfo_ParseFieldNameAttribute_0;

			// Token: 0x040007D0 RID: 2000
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_2_Internal_Tuple_2_PropertyInfo_String_Tuple_2_PropertyInfo_ParseFieldNameAttribute_0;

			// Token: 0x040007D1 RID: 2001
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_3_Internal_String_Tuple_2_PropertyInfo_String_0;

			// Token: 0x040007D2 RID: 2002
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_4_Internal_String_Tuple_2_PropertyInfo_String_0;
		}
	}
}
