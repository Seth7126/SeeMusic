using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x02000132 RID: 306
	public class MutableObjectState : Object
	{
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0003AA5C File Offset: 0x00038C5C
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x0003AAAC File Offset: 0x00038CAC
		public unsafe virtual bool IsNew
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_get_IsNew_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_set_IsNew_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0003AB00 File Offset: 0x00038D00
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x0003AB4C File Offset: 0x00038D4C
		public unsafe virtual string ClassName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_get_ClassName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_set_ClassName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0003ABA8 File Offset: 0x00038DA8
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x0003ABF4 File Offset: 0x00038DF4
		public unsafe virtual string ObjectId
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_get_ObjectId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_set_ObjectId_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0003AC50 File Offset: 0x00038E50
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x0003AC9C File Offset: 0x00038E9C
		public unsafe virtual Nullable<DateTime> UpdatedAt
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_get_UpdatedAt_Public_Virtual_Final_New_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_set_UpdatedAt_Public_set_Void_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0003ACFC File Offset: 0x00038EFC
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x0003AD48 File Offset: 0x00038F48
		public unsafe virtual Nullable<DateTime> CreatedAt
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_get_CreatedAt_Public_Virtual_Final_New_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_set_CreatedAt_Public_set_Void_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0003ADA8 File Offset: 0x00038FA8
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x0003AE00 File Offset: 0x00039000
		public unsafe IDictionary<string, Object> ServerData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_get_ServerData_Public_get_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_set_ServerData_Public_set_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000307 RID: 775
		public unsafe virtual Object this[string key]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026381, XrefRangeEnd = 1026385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0003AECC File Offset: 0x000390CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026385, XrefRangeEnd = 1026389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0003AF34 File Offset: 0x00039134
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1026425, RefRangeEnd = 1026426, XrefRangeStart = 1026389, XrefRangeEnd = 1026425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply(IDictionary<string, IParseFieldOperation> operationSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operationSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_Apply_Public_Void_IDictionary_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0003AF90 File Offset: 0x00039190
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1026470, RefRangeEnd = 1026471, XrefRangeStart = 1026426, XrefRangeEnd = 1026470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply(IObjectState other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_Apply_Public_Void_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0003AFEC File Offset: 0x000391EC
		[CallerCount(0)]
		public unsafe virtual IObjectState MutatedClone(Action<MutableObjectState> func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_MutatedClone_Public_Virtual_Final_New_IObjectState_Action_1_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
			}
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0003B05C File Offset: 0x0003925C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026471, XrefRangeEnd = 1026510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual MutableObjectState MutableClone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MutableObjectState.NativeMethodInfoPtr_MutableClone_Protected_Virtual_New_MutableObjectState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MutableObjectState>(intPtr3) : null;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0003B0C0 File Offset: 0x000392C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026510, XrefRangeEnd = 1026514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<KeyValuePair<string, Object>> System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, Object>>>(intPtr3) : null;
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0003B118 File Offset: 0x00039318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026514, XrefRangeEnd = 1026517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0003B170 File Offset: 0x00039370
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1026526, RefRangeEnd = 1026528, XrefRangeStart = 1026517, XrefRangeEnd = 1026526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MutableObjectState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0003B1BC File Offset: 0x000393BC
		// Note: this type is marked as 'beforefieldinit'.
		static MutableObjectState()
		{
			Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "MutableObjectState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr);
			MutableObjectState.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, "<IsNew>k__BackingField");
			MutableObjectState.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, "<ClassName>k__BackingField");
			MutableObjectState.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, "<ObjectId>k__BackingField");
			MutableObjectState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, "<UpdatedAt>k__BackingField");
			MutableObjectState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, "<CreatedAt>k__BackingField");
			MutableObjectState.NativeFieldInfoPtr_serverData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, "serverData");
			MutableObjectState.NativeMethodInfoPtr_get_IsNew_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664636);
			MutableObjectState.NativeMethodInfoPtr_set_IsNew_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664637);
			MutableObjectState.NativeMethodInfoPtr_get_ClassName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664638);
			MutableObjectState.NativeMethodInfoPtr_set_ClassName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664639);
			MutableObjectState.NativeMethodInfoPtr_get_ObjectId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664640);
			MutableObjectState.NativeMethodInfoPtr_set_ObjectId_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664641);
			MutableObjectState.NativeMethodInfoPtr_get_UpdatedAt_Public_Virtual_Final_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664642);
			MutableObjectState.NativeMethodInfoPtr_set_UpdatedAt_Public_set_Void_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664643);
			MutableObjectState.NativeMethodInfoPtr_get_CreatedAt_Public_Virtual_Final_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664644);
			MutableObjectState.NativeMethodInfoPtr_set_CreatedAt_Public_set_Void_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664645);
			MutableObjectState.NativeMethodInfoPtr_get_ServerData_Public_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664646);
			MutableObjectState.NativeMethodInfoPtr_set_ServerData_Public_set_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664647);
			MutableObjectState.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664648);
			MutableObjectState.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664649);
			MutableObjectState.NativeMethodInfoPtr_Apply_Public_Void_IDictionary_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664650);
			MutableObjectState.NativeMethodInfoPtr_Apply_Public_Void_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664651);
			MutableObjectState.NativeMethodInfoPtr_MutatedClone_Public_Virtual_Final_New_IObjectState_Action_1_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664652);
			MutableObjectState.NativeMethodInfoPtr_MutableClone_Protected_Virtual_New_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664653);
			MutableObjectState.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664654);
			MutableObjectState.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664655);
			MutableObjectState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, 100664656);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00002409 File Offset: 0x00000609
		public MutableObjectState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x0003B408 File Offset: 0x00039608
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x0003B430 File Offset: 0x00039630
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x0003B454 File Offset: 0x00039654
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x0003B47D File Offset: 0x0003967D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0003B4A4 File Offset: 0x000396A4
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x0003B4CD File Offset: 0x000396CD
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0003B4F4 File Offset: 0x000396F4
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x0003B526 File Offset: 0x00039726
		public Nullable<DateTime> field_Private_Nullable_1_DateTime_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0);
				return new Nullable<DateTime>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0003B55C File Offset: 0x0003975C
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x0003B58E File Offset: 0x0003978E
		public Nullable<DateTime> field_Private_Nullable_1_DateTime_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1);
				return new Nullable<DateTime>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTime>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x0003B5C4 File Offset: 0x000397C4
		// (set) Token: 0x06000B53 RID: 2899 RVA: 0x0003B5F8 File Offset: 0x000397F8
		public unsafe IDictionary<string, Object> serverData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_serverData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MutableObjectState.NativeFieldInfoPtr_serverData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0;

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_1;

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeFieldInfoPtr_serverData;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNew_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNew_Public_set_Void_Boolean_0;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeMethodInfoPtr_get_ClassName_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeMethodInfoPtr_set_ClassName_Public_set_Void_String_0;

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectId_Public_set_Void_String_0;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdatedAt_Public_Virtual_Final_New_get_Nullable_1_DateTime_0;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeMethodInfoPtr_set_UpdatedAt_Public_set_Void_Nullable_1_DateTime_0;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeMethodInfoPtr_get_CreatedAt_Public_Virtual_Final_New_get_Nullable_1_DateTime_0;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeMethodInfoPtr_set_CreatedAt_Public_set_Void_Nullable_1_DateTime_0;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerData_Public_get_IDictionary_2_String_Object_0;

		// Token: 0x040007A1 RID: 1953
		private static readonly IntPtr NativeMethodInfoPtr_set_ServerData_Public_set_Void_IDictionary_2_String_Object_0;

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Object_String_0;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x040007A4 RID: 1956
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Void_IDictionary_2_String_IParseFieldOperation_0;

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Void_IObjectState_0;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeMethodInfoPtr_MutatedClone_Public_Virtual_Final_New_IObjectState_Action_1_MutableObjectState_0;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeMethodInfoPtr_MutableClone_Protected_Virtual_New_MutableObjectState_0;

		// Token: 0x040007A8 RID: 1960
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0;

		// Token: 0x040007A9 RID: 1961
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040007AA RID: 1962
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000133 RID: 307
		[ObfuscatedName("Parse.Core.Internal.MutableObjectState/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique : Object
		{
			// Token: 0x06000B54 RID: 2900 RVA: 0x0003B620 File Offset: 0x00039820
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B55 RID: 2901 RVA: 0x0003B66C File Offset: 0x0003986C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026379, XrefRangeEnd = 1026380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _MutableClone_b__30_0(KeyValuePair<string, Object> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__MutableClone_b__30_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B56 RID: 2902 RVA: 0x0003B6D4 File Offset: 0x000398D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026380, XrefRangeEnd = 1026381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _MutableClone_b__30_1(KeyValuePair<string, Object> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__MutableClone_b__30_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B57 RID: 2903 RVA: 0x0003B748 File Offset: 0x00039948
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique()
			{
				Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MutableObjectState>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr);
				MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9");
				MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9__30_0");
				MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9__30_1");
				MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664658);
				MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__MutableClone_b__30_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664659);
				MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__MutableClone_b__30_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664660);
			}

			// Token: 0x06000B58 RID: 2904 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000308 RID: 776
			// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0003B7EC File Offset: 0x000399EC
			// (set) Token: 0x06000B5A RID: 2906 RVA: 0x0003B817 File Offset: 0x00039A17
			public unsafe static MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000309 RID: 777
			// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0003B82C File Offset: 0x00039A2C
			// (set) Token: 0x06000B5C RID: 2908 RVA: 0x0003B857 File Offset: 0x00039A57
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700030A RID: 778
			// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0003B86C File Offset: 0x00039A6C
			// (set) Token: 0x06000B5E RID: 2910 RVA: 0x0003B897 File Offset: 0x00039A97
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MutableObjectState.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007AB RID: 1963
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040007AC RID: 1964
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x040007AD RID: 1965
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x040007AE RID: 1966
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040007AF RID: 1967
			private static readonly IntPtr NativeMethodInfoPtr__MutableClone_b__30_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x040007B0 RID: 1968
			private static readonly IntPtr NativeMethodInfoPtr__MutableClone_b__30_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
