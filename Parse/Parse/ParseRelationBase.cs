using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x02000096 RID: 150
	public class ParseRelationBase : Object
	{
		// Token: 0x06000534 RID: 1332 RVA: 0x0001D830 File Offset: 0x0001BA30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1016590, RefRangeEnd = 1016591, XrefRangeStart = 1016587, XrefRangeEnd = 1016590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelationBase(ParseObject parent, string key)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001D8AC File Offset: 0x0001BAAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1016595, RefRangeEnd = 1016596, XrefRangeStart = 1016591, XrefRangeEnd = 1016595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelationBase(ParseObject parent, string key, string targetClassName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetClassName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001D940 File Offset: 0x0001BB40
		public unsafe static IObjectSubclassingController SubclassingController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016596, XrefRangeEnd = 1016604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectSubclassingController>(intPtr3) : null;
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001D988 File Offset: 0x0001BB88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016604, XrefRangeEnd = 1016606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureParentAndKey(ParseObject parent, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_EnsureParentAndKey_Internal_Void_ParseObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001D9FC File Offset: 0x0001BBFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1016621, RefRangeEnd = 1016622, XrefRangeStart = 1016606, XrefRangeEnd = 1016621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(ParseObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_Add_Internal_Void_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001DA58 File Offset: 0x0001BC58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1016637, RefRangeEnd = 1016638, XrefRangeStart = 1016622, XrefRangeEnd = 1016637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(ParseObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_Remove_Internal_Void_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001DAB4 File Offset: 0x0001BCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016638, XrefRangeEnd = 1016655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionary<string, Object> Parse_Common_Internal_IJsonConvertible_ToJSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001DB0C File Offset: 0x0001BD0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016655, XrefRangeEnd = 1016662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> GetQuery<T>() where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.MethodInfoStoreGeneric_GetQuery_Internal_ParseQuery_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0001DB64 File Offset: 0x0001BD64
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x0001DBB0 File Offset: 0x0001BDB0
		public unsafe string TargetClassName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_get_TargetClassName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_set_TargetClassName_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001DC0C File Offset: 0x0001BE0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1016753, RefRangeEnd = 1016754, XrefRangeStart = 1016662, XrefRangeEnd = 1016753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseRelationBase CreateRelation(ParseObject parent, string key, string targetClassName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetClassName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.NativeMethodInfoPtr_CreateRelation_Internal_Static_ParseRelationBase_ParseObject_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseRelationBase>(intPtr3) : null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001DC9C File Offset: 0x0001BE9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseRelation<T> CreateRelation<T>(ParseObject parent, string key, string targetClassName) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetClassName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.MethodInfoStoreGeneric_CreateRelation_Private_Static_ParseRelation_1_T_ParseObject_String_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseRelation<T>>(intPtr3) : null;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001DD2C File Offset: 0x0001BF2C
		// Note: this type is marked as 'beforefieldinit'.
		static ParseRelationBase()
		{
			Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseRelationBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr);
			ParseRelationBase.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, "parent");
			ParseRelationBase.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, "key");
			ParseRelationBase.NativeFieldInfoPtr_targetClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, "targetClassName");
			ParseRelationBase.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663946);
			ParseRelationBase.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663947);
			ParseRelationBase.NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663948);
			ParseRelationBase.NativeMethodInfoPtr_EnsureParentAndKey_Internal_Void_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663949);
			ParseRelationBase.NativeMethodInfoPtr_Add_Internal_Void_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663950);
			ParseRelationBase.NativeMethodInfoPtr_Remove_Internal_Void_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663951);
			ParseRelationBase.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663952);
			ParseRelationBase.NativeMethodInfoPtr_GetQuery_Internal_ParseQuery_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663953);
			ParseRelationBase.NativeMethodInfoPtr_get_TargetClassName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663954);
			ParseRelationBase.NativeMethodInfoPtr_set_TargetClassName_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663955);
			ParseRelationBase.NativeMethodInfoPtr_CreateRelation_Internal_Static_ParseRelationBase_ParseObject_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663956);
			ParseRelationBase.NativeMethodInfoPtr_CreateRelation_Private_Static_ParseRelation_1_T_ParseObject_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, 100663957);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00002409 File Offset: 0x00000609
		public ParseRelationBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0001DE88 File Offset: 0x0001C088
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0001DEBC File Offset: 0x0001C0BC
		public unsafe ParseObject parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.NativeFieldInfoPtr_parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001DEE4 File Offset: 0x0001C0E4
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0001DF0D File Offset: 0x0001C10D
		public unsafe string key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.NativeFieldInfoPtr_key);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001DF34 File Offset: 0x0001C134
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0001DF5D File Offset: 0x0001C15D
		public unsafe string targetClassName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.NativeFieldInfoPtr_targetClassName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.NativeFieldInfoPtr_targetClassName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeFieldInfoPtr_parent;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeFieldInfoPtr_key;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeFieldInfoPtr_targetClassName;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_String_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_EnsureParentAndKey_Internal_Void_ParseObject_String_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_ParseObject_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Internal_Void_ParseObject_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_GetQuery_Internal_ParseQuery_1_T_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetClassName_Internal_get_String_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetClassName_Internal_set_Void_String_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_CreateRelation_Internal_Static_ParseRelationBase_ParseObject_String_String_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_CreateRelation_Private_Static_ParseRelation_1_T_ParseObject_String_String_0;

		// Token: 0x02000097 RID: 151
		[ObfuscatedName("Parse.ParseRelationBase/<>c__DisplayClass15_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique : Object
		{
			// Token: 0x06000548 RID: 1352 RVA: 0x0001DF84 File Offset: 0x0001C184
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000549 RID: 1353 RVA: 0x0001DFD0 File Offset: 0x0001C1D0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique()
			{
				Il2CppClassPointerStore<ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique>.NativeClassPtr);
				ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique>.NativeClassPtr, "parent");
				ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique>.NativeClassPtr, "key");
				ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_targetClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique>.NativeClassPtr, "targetClassName");
				ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique>.NativeClassPtr, 100663958);
			}

			// Token: 0x0600054A RID: 1354 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001E04C File Offset: 0x0001C24C
			// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001E080 File Offset: 0x0001C280
			public unsafe ParseObject parent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_parent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001E0A8 File Offset: 0x0001C2A8
			// (set) Token: 0x0600054E RID: 1358 RVA: 0x0001E0D1 File Offset: 0x0001C2D1
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001E0F8 File Offset: 0x0001C2F8
			// (set) Token: 0x06000550 RID: 1360 RVA: 0x0001E121 File Offset: 0x0001C321
			public unsafe string targetClassName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_targetClassName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationBase.ObjectCompilerGeneratedNPrivateSealedPapaStketaStUnique.NativeFieldInfoPtr_targetClassName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040003DE RID: 990
			private static readonly IntPtr NativeFieldInfoPtr_parent;

			// Token: 0x040003DF RID: 991
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x040003E0 RID: 992
			private static readonly IntPtr NativeFieldInfoPtr_targetClassName;

			// Token: 0x040003E1 RID: 993
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000098 RID: 152
		private sealed class MethodInfoStoreGeneric_GetQuery_Internal_ParseQuery_1_T_0<T>
		{
			// Token: 0x040003E2 RID: 994
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseRelationBase.NativeMethodInfoPtr_GetQuery_Internal_ParseQuery_1_T_0, Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_CreateRelation_Private_Static_ParseRelation_1_T_ParseObject_String_String_0<T>
		{
			// Token: 0x040003E3 RID: 995
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseRelationBase.NativeMethodInfoPtr_CreateRelation_Private_Static_ParseRelation_1_T_ParseObject_String_String_0, Il2CppClassPointerStore<ParseRelationBase>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
