using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000309 RID: 777
	public class CallSite<T> : CallSite where T : class
	{
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x0008DFC4 File Offset: 0x0008C1C4
		public unsafe T Update
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871687, XrefRangeEnd = 871688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_get_Update_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x0008E014 File Offset: 0x0008C214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871688, XrefRangeEnd = 871690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallSite(CallSiteBinder binder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr__ctor_Private_Void_CallSiteBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0008E078 File Offset: 0x0008C278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871690, XrefRangeEnd = 871691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallSite()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x0008E0C4 File Offset: 0x0008C2C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871691, XrefRangeEnd = 871693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallSite<T> CreateMatchMaker()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_CreateMatchMaker_Internal_CallSite_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSite<T>>(intPtr3) : null;
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x0008E11C File Offset: 0x0008C31C
		[CallerCount(312)]
		[CachedScanResults(RefRangeStart = 871709, RefRangeEnd = 872021, XrefRangeStart = 871693, XrefRangeEnd = 871709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSite<T> Create(CallSiteBinder binder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_Create_Public_Static_CallSite_1_T_CallSiteBinder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSite<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x0008E17C File Offset: 0x0008C37C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872021, XrefRangeEnd = 872022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetUpdateDelegate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_GetUpdateDelegate_Private_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x0008E1CC File Offset: 0x0008C3CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872022, XrefRangeEnd = 872023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetUpdateDelegate(ref T addr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(addr);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_GetUpdateDelegate_Private_T_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				addr = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0008E254 File Offset: 0x0008C454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872023, XrefRangeEnd = 872036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRule(T newRule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = newRule;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref newRule;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_AddRule_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0008E2EC File Offset: 0x0008C4EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872036, XrefRangeEnd = 872039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveRule(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_MoveRule_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0008E340 File Offset: 0x0008C540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872039, XrefRangeEnd = 872051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T MakeUpdateDelegate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_MakeUpdateDelegate_Internal_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0008E390 File Offset: 0x0008C590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872051, XrefRangeEnd = 872369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CreateCustomUpdateDelegate(MethodInfo invoke)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(invoke);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_CreateCustomUpdateDelegate_Private_T_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x0008E3F4 File Offset: 0x0008C5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872369, XrefRangeEnd = 872415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CreateCustomNoMatchDelegate(MethodInfo invoke)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(invoke);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_CreateCustomNoMatchDelegate_Private_T_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x0008E458 File Offset: 0x0008C658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872415, XrefRangeEnd = 872423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression Convert(Expression arg, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.NativeMethodInfoPtr_Convert_Private_Static_Expression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0008E4D0 File Offset: 0x0008C6D0
		// Note: this type is marked as 'beforefieldinit'.
		static CallSite()
		{
			Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Runtime.CompilerServices", "CallSite`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr);
			CallSite<T>.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, "Target");
			CallSite<T>.NativeFieldInfoPtr_Rules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, "Rules");
			CallSite<T>.NativeFieldInfoPtr_s_cachedUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, "s_cachedUpdate");
			CallSite<T>.NativeFieldInfoPtr_s_cachedNoMatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, "s_cachedNoMatch");
			CallSite<T>.NativeMethodInfoPtr_get_Update_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666391);
			CallSite<T>.NativeMethodInfoPtr__ctor_Private_Void_CallSiteBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666392);
			CallSite<T>.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666393);
			CallSite<T>.NativeMethodInfoPtr_CreateMatchMaker_Internal_CallSite_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666394);
			CallSite<T>.NativeMethodInfoPtr_Create_Public_Static_CallSite_1_T_CallSiteBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666395);
			CallSite<T>.NativeMethodInfoPtr_GetUpdateDelegate_Private_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666396);
			CallSite<T>.NativeMethodInfoPtr_GetUpdateDelegate_Private_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666397);
			CallSite<T>.NativeMethodInfoPtr_AddRule_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666398);
			CallSite<T>.NativeMethodInfoPtr_MoveRule_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666399);
			CallSite<T>.NativeMethodInfoPtr_MakeUpdateDelegate_Internal_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666400);
			CallSite<T>.NativeMethodInfoPtr_CreateCustomUpdateDelegate_Private_T_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666401);
			CallSite<T>.NativeMethodInfoPtr_CreateCustomNoMatchDelegate_Private_T_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666402);
			CallSite<T>.NativeMethodInfoPtr_Convert_Private_Static_Expression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, 100666403);
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0008E68F File Offset: 0x0008C88F
		public CallSite(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x0008E698 File Offset: 0x0008C898
		// (set) Token: 0x0600195F RID: 6495 RVA: 0x0008E6C4 File Offset: 0x0008C8C4
		public unsafe T Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite<T>.NativeFieldInfoPtr_Target);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite<T>.NativeFieldInfoPtr_Target);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x0008E780 File Offset: 0x0008C980
		// (set) Token: 0x06001961 RID: 6497 RVA: 0x0008E7A9 File Offset: 0x0008C9A9
		public unsafe Il2CppArrayBase<T> Rules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite<T>.NativeFieldInfoPtr_Rules);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite<T>.NativeFieldInfoPtr_Rules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x0008E7D0 File Offset: 0x0008C9D0
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x0008E7F4 File Offset: 0x0008C9F4
		public unsafe static T s_cachedUpdate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CallSite<T>.NativeFieldInfoPtr_s_cachedUpdate, (void*)(&intPtr));
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, false);
			}
			set
			{
				IntPtr nativeFieldInfoPtr_s_cachedUpdate = CallSite<T>.NativeFieldInfoPtr_s_cachedUpdate;
				ref T ptr2;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					if (!(t is string))
					{
						ref T ptr = (ptr2 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
						if ((ref ptr) != null)
						{
							ptr2 = ref ptr;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr)))
							{
								ptr2 = IL2CPP.il2cpp_object_unbox(ref ptr);
							}
						}
					}
					else
					{
						ptr2 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr2 = ref value;
				}
				IL2CPP.il2cpp_field_static_set_value(nativeFieldInfoPtr_s_cachedUpdate, (void*)(&ptr2));
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x0008E868 File Offset: 0x0008CA68
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x0008E88C File Offset: 0x0008CA8C
		public unsafe static T s_cachedNoMatch
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CallSite<T>.NativeFieldInfoPtr_s_cachedNoMatch, (void*)(&intPtr));
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, false);
			}
			set
			{
				IntPtr nativeFieldInfoPtr_s_cachedNoMatch = CallSite<T>.NativeFieldInfoPtr_s_cachedNoMatch;
				ref T ptr2;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					if (!(t is string))
					{
						ref T ptr = (ptr2 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
						if ((ref ptr) != null)
						{
							ptr2 = ref ptr;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr)))
							{
								ptr2 = IL2CPP.il2cpp_object_unbox(ref ptr);
							}
						}
					}
					else
					{
						ptr2 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr2 = ref value;
				}
				IL2CPP.il2cpp_field_static_set_value(nativeFieldInfoPtr_s_cachedNoMatch, (void*)(&ptr2));
			}
		}

		// Token: 0x04001102 RID: 4354
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x04001103 RID: 4355
		private static readonly IntPtr NativeFieldInfoPtr_Rules;

		// Token: 0x04001104 RID: 4356
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedUpdate;

		// Token: 0x04001105 RID: 4357
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedNoMatch;

		// Token: 0x04001106 RID: 4358
		private static readonly IntPtr NativeMethodInfoPtr_get_Update_Public_get_T_0;

		// Token: 0x04001107 RID: 4359
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_CallSiteBinder_0;

		// Token: 0x04001108 RID: 4360
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04001109 RID: 4361
		private static readonly IntPtr NativeMethodInfoPtr_CreateMatchMaker_Internal_CallSite_1_T_0;

		// Token: 0x0400110A RID: 4362
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_CallSite_1_T_CallSiteBinder_0;

		// Token: 0x0400110B RID: 4363
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdateDelegate_Private_T_0;

		// Token: 0x0400110C RID: 4364
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdateDelegate_Private_T_byref_T_0;

		// Token: 0x0400110D RID: 4365
		private static readonly IntPtr NativeMethodInfoPtr_AddRule_Internal_Void_T_0;

		// Token: 0x0400110E RID: 4366
		private static readonly IntPtr NativeMethodInfoPtr_MoveRule_Internal_Void_Int32_0;

		// Token: 0x0400110F RID: 4367
		private static readonly IntPtr NativeMethodInfoPtr_MakeUpdateDelegate_Internal_T_0;

		// Token: 0x04001110 RID: 4368
		private static readonly IntPtr NativeMethodInfoPtr_CreateCustomUpdateDelegate_Private_T_MethodInfo_0;

		// Token: 0x04001111 RID: 4369
		private static readonly IntPtr NativeMethodInfoPtr_CreateCustomNoMatchDelegate_Private_T_MethodInfo_0;

		// Token: 0x04001112 RID: 4370
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Private_Static_Expression_Expression_Type_0;

		// Token: 0x0200030A RID: 778
		[ObfuscatedName("System.Runtime.CompilerServices.CallSite`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique : Object
		{
			// Token: 0x06001966 RID: 6502 RVA: 0x0008E900 File Offset: 0x0008CB00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001967 RID: 6503 RVA: 0x0008E94C File Offset: 0x0008CB4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871671, XrefRangeEnd = 871676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParameterExpression _CreateCustomUpdateDelegate_b__20_0(ParameterInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__CreateCustomUpdateDelegate_b__20_0_Internal_ParameterExpression_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
				}
			}

			// Token: 0x06001968 RID: 6504 RVA: 0x0008E9BC File Offset: 0x0008CBBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871676, XrefRangeEnd = 871682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Expression _CreateCustomUpdateDelegate_b__20_1(ParameterExpression p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__CreateCustomUpdateDelegate_b__20_1_Internal_Expression_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06001969 RID: 6505 RVA: 0x0008EA2C File Offset: 0x0008CC2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871682, XrefRangeEnd = 871687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParameterExpression _CreateCustomNoMatchDelegate_b__21_0(ParameterInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__CreateCustomNoMatchDelegate_b__21_0_Internal_ParameterExpression_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
				}
			}

			// Token: 0x0600196A RID: 6506 RVA: 0x0008EA9C File Offset: 0x0008CC9C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique()
			{
				Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CallSite<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr);
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, "<>9");
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, "<>9__20_0");
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__20_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, "<>9__20_1");
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__21_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, "<>9__21_0");
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, 100666405);
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__CreateCustomUpdateDelegate_b__20_0_Internal_ParameterExpression_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, 100666406);
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__CreateCustomUpdateDelegate_b__20_1_Internal_Expression_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, 100666407);
				CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeMethodInfoPtr__CreateCustomNoMatchDelegate_b__21_0_Internal_ParameterExpression_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>.NativeClassPtr, 100666408);
			}

			// Token: 0x0600196B RID: 6507 RVA: 0x00002075 File Offset: 0x00000275
			public ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000663 RID: 1635
			// (get) Token: 0x0600196C RID: 6508 RVA: 0x0008EBA4 File Offset: 0x0008CDA4
			// (set) Token: 0x0600196D RID: 6509 RVA: 0x0008EBCF File Offset: 0x0008CDCF
			public unsafe static CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000664 RID: 1636
			// (get) Token: 0x0600196E RID: 6510 RVA: 0x0008EBE4 File Offset: 0x0008CDE4
			// (set) Token: 0x0600196F RID: 6511 RVA: 0x0008EC0F File Offset: 0x0008CE0F
			public unsafe static Converter<ParameterInfo, ParameterExpression> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Converter<ParameterInfo, ParameterExpression>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000665 RID: 1637
			// (get) Token: 0x06001970 RID: 6512 RVA: 0x0008EC24 File Offset: 0x0008CE24
			// (set) Token: 0x06001971 RID: 6513 RVA: 0x0008EC4F File Offset: 0x0008CE4F
			public unsafe static Converter<ParameterExpression, Expression> __9__20_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__20_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Converter<ParameterExpression, Expression>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__20_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000666 RID: 1638
			// (get) Token: 0x06001972 RID: 6514 RVA: 0x0008EC64 File Offset: 0x0008CE64
			// (set) Token: 0x06001973 RID: 6515 RVA: 0x0008EC8F File Offset: 0x0008CE8F
			public unsafe static Converter<ParameterInfo, ParameterExpression> __9__21_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__21_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Converter<ParameterInfo, ParameterExpression>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CallSite<T>.ObjectCompilerGeneratedNPrivateSealed1TCo2PaExPaCo2PaUnique.NativeFieldInfoPtr___9__21_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001113 RID: 4371
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001114 RID: 4372
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x04001115 RID: 4373
			private static readonly IntPtr NativeFieldInfoPtr___9__20_1;

			// Token: 0x04001116 RID: 4374
			private static readonly IntPtr NativeFieldInfoPtr___9__21_0;

			// Token: 0x04001117 RID: 4375
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001118 RID: 4376
			private static readonly IntPtr NativeMethodInfoPtr__CreateCustomUpdateDelegate_b__20_0_Internal_ParameterExpression_ParameterInfo_0;

			// Token: 0x04001119 RID: 4377
			private static readonly IntPtr NativeMethodInfoPtr__CreateCustomUpdateDelegate_b__20_1_Internal_Expression_ParameterExpression_0;

			// Token: 0x0400111A RID: 4378
			private static readonly IntPtr NativeMethodInfoPtr__CreateCustomNoMatchDelegate_b__21_0_Internal_ParameterExpression_ParameterInfo_0;
		}
	}
}
