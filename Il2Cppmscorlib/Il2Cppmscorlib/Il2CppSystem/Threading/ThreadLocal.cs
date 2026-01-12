using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200027D RID: 637
	public class ThreadLocal<T> : Object
	{
		// Token: 0x06001F06 RID: 7942 RVA: 0x000B6CB8 File Offset: 0x000B4EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291171, XrefRangeEnd = 1291176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadLocal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000B6D04 File Offset: 0x000B4F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291176, XrefRangeEnd = 1291200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadLocal(Func<T> valueFactory)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr__ctor_Public_Void_Func_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000B6D68 File Offset: 0x000B4F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291200, XrefRangeEnd = 1291204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(Func<T> valueFactory, bool trackAllValues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackAllValues;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_Initialize_Private_Void_Func_1_T_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x000B6DD4 File Offset: 0x000B4FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291204, XrefRangeEnd = 1291207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThreadLocal<T>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x000B6E24 File Offset: 0x000B5024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291207, XrefRangeEnd = 1291215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x000B6E68 File Offset: 0x000B5068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291215, XrefRangeEnd = 1291239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThreadLocal<T>.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x000B6EC8 File Offset: 0x000B50C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291239, XrefRangeEnd = 1291243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThreadLocal<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x000B6F20 File Offset: 0x000B5120
		// (set) Token: 0x06001F0E RID: 7950 RVA: 0x000B6F70 File Offset: 0x000B5170
		public unsafe T Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1291249, RefRangeEnd = 1291250, XrefRangeStart = 1291243, XrefRangeEnd = 1291249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_get_Value_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1291257, RefRangeEnd = 1291261, XrefRangeStart = 1291250, XrefRangeEnd = 1291257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_set_Value_Public_set_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x000B7008 File Offset: 0x000B5208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291261, XrefRangeEnd = 1291266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetValueSlow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_GetValueSlow_Private_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x000B7058 File Offset: 0x000B5258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291266, XrefRangeEnd = 1291295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValueSlow(T value, Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> slotArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slotArray);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_SetValueSlow_Private_Void_T_Il2CppReferenceArray_1_LinkedSlotVolatile_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000B7108 File Offset: 0x000B5308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291295, XrefRangeEnd = 1291316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateLinkedSlot(Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> slotArray, int id, T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slotArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_CreateLinkedSlot_Private_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001F12 RID: 7954 RVA: 0x000B71CC File Offset: 0x000B53CC
		public unsafe bool IsValueCreated
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291316, XrefRangeEnd = 1291321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_get_IsValueCreated_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000B721C File Offset: 0x000B541C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291321, XrefRangeEnd = 1291337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GrowTable(ref Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> table, int minLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_GrowTable_Private_Void_byref_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x000B728C File Offset: 0x000B548C
		[CallerCount(0)]
		public unsafe static int GetNewTableSize(int minSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.NativeMethodInfoPtr_GetNewTableSize_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x000B72E0 File Offset: 0x000B54E0
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadLocal()
		{
			Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadLocal`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr);
			ThreadLocal<T>.NativeFieldInfoPtr_m_valueFactory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "m_valueFactory");
			ThreadLocal<T>.NativeFieldInfoPtr_ts_slotArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "ts_slotArray");
			ThreadLocal<T>.NativeFieldInfoPtr_ts_finalizationHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "ts_finalizationHelper");
			ThreadLocal<T>.NativeFieldInfoPtr_m_idComplement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "m_idComplement");
			ThreadLocal<T>.NativeFieldInfoPtr_m_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "m_initialized");
			ThreadLocal<T>.NativeFieldInfoPtr_s_idManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "s_idManager");
			ThreadLocal<T>.NativeFieldInfoPtr_m_linkedSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "m_linkedSlot");
			ThreadLocal<T>.NativeFieldInfoPtr_m_trackAllValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "m_trackAllValues");
			ThreadLocal<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100667999);
			ThreadLocal<T>.NativeMethodInfoPtr__ctor_Public_Void_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668000);
			ThreadLocal<T>.NativeMethodInfoPtr_Initialize_Private_Void_Func_1_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668001);
			ThreadLocal<T>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668002);
			ThreadLocal<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668003);
			ThreadLocal<T>.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668004);
			ThreadLocal<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668005);
			ThreadLocal<T>.NativeMethodInfoPtr_get_Value_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668006);
			ThreadLocal<T>.NativeMethodInfoPtr_set_Value_Public_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668007);
			ThreadLocal<T>.NativeMethodInfoPtr_GetValueSlow_Private_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668008);
			ThreadLocal<T>.NativeMethodInfoPtr_SetValueSlow_Private_Void_T_Il2CppReferenceArray_1_LinkedSlotVolatile_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668009);
			ThreadLocal<T>.NativeMethodInfoPtr_CreateLinkedSlot_Private_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668010);
			ThreadLocal<T>.NativeMethodInfoPtr_get_IsValueCreated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668011);
			ThreadLocal<T>.NativeMethodInfoPtr_GrowTable_Private_Void_byref_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668012);
			ThreadLocal<T>.NativeMethodInfoPtr_GetNewTableSize_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, 100668013);
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0000215C File Offset: 0x0000035C
		public ThreadLocal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001F17 RID: 7959 RVA: 0x000B7518 File Offset: 0x000B5718
		// (set) Token: 0x06001F18 RID: 7960 RVA: 0x000B754C File Offset: 0x000B574C
		public unsafe Func<T> m_valueFactory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_valueFactory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_valueFactory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001F19 RID: 7961 RVA: 0x000B7574 File Offset: 0x000B5774
		// (set) Token: 0x06001F1A RID: 7962 RVA: 0x000B759F File Offset: 0x000B579F
		public unsafe static Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> ts_slotArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadLocal<T>.NativeFieldInfoPtr_ts_slotArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadLocal<T>.NativeFieldInfoPtr_ts_slotArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001F1B RID: 7963 RVA: 0x000B75B4 File Offset: 0x000B57B4
		// (set) Token: 0x06001F1C RID: 7964 RVA: 0x000B75DF File Offset: 0x000B57DF
		public unsafe static ThreadLocal<T>.FinalizationHelper ts_finalizationHelper
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadLocal<T>.NativeFieldInfoPtr_ts_finalizationHelper, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<T>.FinalizationHelper>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadLocal<T>.NativeFieldInfoPtr_ts_finalizationHelper, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001F1D RID: 7965 RVA: 0x000B75F4 File Offset: 0x000B57F4
		// (set) Token: 0x06001F1E RID: 7966 RVA: 0x000B761C File Offset: 0x000B581C
		public unsafe int m_idComplement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_idComplement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_idComplement)) = value;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001F1F RID: 7967 RVA: 0x000B7640 File Offset: 0x000B5840
		// (set) Token: 0x06001F20 RID: 7968 RVA: 0x000B7668 File Offset: 0x000B5868
		public unsafe bool m_initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_initialized)) = value;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x000B768C File Offset: 0x000B588C
		// (set) Token: 0x06001F22 RID: 7970 RVA: 0x000B76B7 File Offset: 0x000B58B7
		public unsafe static ThreadLocal<T>.IdManager s_idManager
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadLocal<T>.NativeFieldInfoPtr_s_idManager, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<T>.IdManager>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadLocal<T>.NativeFieldInfoPtr_s_idManager, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001F23 RID: 7971 RVA: 0x000B76CC File Offset: 0x000B58CC
		// (set) Token: 0x06001F24 RID: 7972 RVA: 0x000B7700 File Offset: 0x000B5900
		public unsafe ThreadLocal<T>.LinkedSlot m_linkedSlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_linkedSlot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<T>.LinkedSlot>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_linkedSlot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001F25 RID: 7973 RVA: 0x000B7728 File Offset: 0x000B5928
		// (set) Token: 0x06001F26 RID: 7974 RVA: 0x000B7750 File Offset: 0x000B5950
		public unsafe bool m_trackAllValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_trackAllValues);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.NativeFieldInfoPtr_m_trackAllValues)) = value;
			}
		}

		// Token: 0x04001DE5 RID: 7653
		private static readonly IntPtr NativeFieldInfoPtr_m_valueFactory;

		// Token: 0x04001DE6 RID: 7654
		private static readonly IntPtr NativeFieldInfoPtr_ts_slotArray;

		// Token: 0x04001DE7 RID: 7655
		private static readonly IntPtr NativeFieldInfoPtr_ts_finalizationHelper;

		// Token: 0x04001DE8 RID: 7656
		private static readonly IntPtr NativeFieldInfoPtr_m_idComplement;

		// Token: 0x04001DE9 RID: 7657
		private static readonly IntPtr NativeFieldInfoPtr_m_initialized;

		// Token: 0x04001DEA RID: 7658
		private static readonly IntPtr NativeFieldInfoPtr_s_idManager;

		// Token: 0x04001DEB RID: 7659
		private static readonly IntPtr NativeFieldInfoPtr_m_linkedSlot;

		// Token: 0x04001DEC RID: 7660
		private static readonly IntPtr NativeFieldInfoPtr_m_trackAllValues;

		// Token: 0x04001DED RID: 7661
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001DEE RID: 7662
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Func_1_T_0;

		// Token: 0x04001DEF RID: 7663
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_Func_1_T_Boolean_0;

		// Token: 0x04001DF0 RID: 7664
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001DF1 RID: 7665
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001DF2 RID: 7666
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001DF3 RID: 7667
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001DF4 RID: 7668
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_T_0;

		// Token: 0x04001DF5 RID: 7669
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_T_0;

		// Token: 0x04001DF6 RID: 7670
		private static readonly IntPtr NativeMethodInfoPtr_GetValueSlow_Private_T_0;

		// Token: 0x04001DF7 RID: 7671
		private static readonly IntPtr NativeMethodInfoPtr_SetValueSlow_Private_Void_T_Il2CppReferenceArray_1_LinkedSlotVolatile_T_0;

		// Token: 0x04001DF8 RID: 7672
		private static readonly IntPtr NativeMethodInfoPtr_CreateLinkedSlot_Private_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Int32_T_0;

		// Token: 0x04001DF9 RID: 7673
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueCreated_Public_get_Boolean_0;

		// Token: 0x04001DFA RID: 7674
		private static readonly IntPtr NativeMethodInfoPtr_GrowTable_Private_Void_byref_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Int32_0;

		// Token: 0x04001DFB RID: 7675
		private static readonly IntPtr NativeMethodInfoPtr_GetNewTableSize_Private_Static_Int32_Int32_0;

		// Token: 0x0200027E RID: 638
		public sealed class LinkedSlotVolatile : ValueType
		{
			// Token: 0x06001F27 RID: 7975 RVA: 0x000B7774 File Offset: 0x000B5974
			// Note: this type is marked as 'beforefieldinit'.
			static LinkedSlotVolatile()
			{
				Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlotVolatile>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "LinkedSlotVolatile"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlotVolatile>.NativeClassPtr);
				ThreadLocal<T>.LinkedSlotVolatile.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlotVolatile>.NativeClassPtr, "Value");
			}

			// Token: 0x06001F28 RID: 7976 RVA: 0x00007B0B File Offset: 0x00005D0B
			public LinkedSlotVolatile(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001F29 RID: 7977 RVA: 0x000B77EE File Offset: 0x000B59EE
			public LinkedSlotVolatile()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlotVolatile>.NativeClassPtr))
			{
			}

			// Token: 0x170005D8 RID: 1496
			// (get) Token: 0x06001F2A RID: 7978 RVA: 0x000B7800 File Offset: 0x000B5A00
			// (set) Token: 0x06001F2B RID: 7979 RVA: 0x000B7834 File Offset: 0x000B5A34
			public unsafe ThreadLocal<T>.LinkedSlot Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlotVolatile.NativeFieldInfoPtr_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<T>.LinkedSlot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlotVolatile.NativeFieldInfoPtr_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001DFC RID: 7676
			private static readonly IntPtr NativeFieldInfoPtr_Value;
		}

		// Token: 0x0200027F RID: 639
		public sealed class LinkedSlot : Object
		{
			// Token: 0x06001F2C RID: 7980 RVA: 0x000B785C File Offset: 0x000B5A5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291103, XrefRangeEnd = 1291106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LinkedSlot(Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> slotArray)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(slotArray);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.LinkedSlot.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001F2D RID: 7981 RVA: 0x000B78C0 File Offset: 0x000B5AC0
			// Note: this type is marked as 'beforefieldinit'.
			static LinkedSlot()
			{
				Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "LinkedSlot"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr);
				ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr, "Next");
				ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Previous = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr, "Previous");
				ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_SlotArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr, "SlotArray");
				ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr, "Value");
				ThreadLocal<T>.LinkedSlot.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>.LinkedSlot>.NativeClassPtr, 100668015);
			}

			// Token: 0x06001F2E RID: 7982 RVA: 0x0000215C File Offset: 0x0000035C
			public LinkedSlot(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005D9 RID: 1497
			// (get) Token: 0x06001F2F RID: 7983 RVA: 0x000B798C File Offset: 0x000B5B8C
			// (set) Token: 0x06001F30 RID: 7984 RVA: 0x000B79C0 File Offset: 0x000B5BC0
			public unsafe ThreadLocal<T>.LinkedSlot Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<T>.LinkedSlot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005DA RID: 1498
			// (get) Token: 0x06001F31 RID: 7985 RVA: 0x000B79E8 File Offset: 0x000B5BE8
			// (set) Token: 0x06001F32 RID: 7986 RVA: 0x000B7A1C File Offset: 0x000B5C1C
			public unsafe ThreadLocal<T>.LinkedSlot Previous
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Previous);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<T>.LinkedSlot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Previous), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005DB RID: 1499
			// (get) Token: 0x06001F33 RID: 7987 RVA: 0x000B7A44 File Offset: 0x000B5C44
			// (set) Token: 0x06001F34 RID: 7988 RVA: 0x000B7A78 File Offset: 0x000B5C78
			public unsafe Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> SlotArray
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_SlotArray);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_SlotArray), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005DC RID: 1500
			// (get) Token: 0x06001F35 RID: 7989 RVA: 0x000B7AA0 File Offset: 0x000B5CA0
			// (set) Token: 0x06001F36 RID: 7990 RVA: 0x000B7ACC File Offset: 0x000B5CCC
			public unsafe T Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Value);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.LinkedSlot.NativeFieldInfoPtr_Value);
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

			// Token: 0x04001DFD RID: 7677
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x04001DFE RID: 7678
			private static readonly IntPtr NativeFieldInfoPtr_Previous;

			// Token: 0x04001DFF RID: 7679
			private static readonly IntPtr NativeFieldInfoPtr_SlotArray;

			// Token: 0x04001E00 RID: 7680
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x04001E01 RID: 7681
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_0;
		}

		// Token: 0x02000280 RID: 640
		public class IdManager : Object
		{
			// Token: 0x06001F37 RID: 7991 RVA: 0x000B7B88 File Offset: 0x000B5D88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291106, XrefRangeEnd = 1291122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetId()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.IdManager.NativeMethodInfoPtr_GetId_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001F38 RID: 7992 RVA: 0x000B7BD8 File Offset: 0x000B5DD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291122, XrefRangeEnd = 1291129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ReturnId(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref id;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.IdManager.NativeMethodInfoPtr_ReturnId_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001F39 RID: 7993 RVA: 0x000B7C2C File Offset: 0x000B5E2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291129, XrefRangeEnd = 1291147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdManager()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.IdManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F3A RID: 7994 RVA: 0x000B7C78 File Offset: 0x000B5E78
			// Note: this type is marked as 'beforefieldinit'.
			static IdManager()
			{
				Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "IdManager"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr);
				ThreadLocal<T>.IdManager.NativeFieldInfoPtr_m_nextIdToTry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr, "m_nextIdToTry");
				ThreadLocal<T>.IdManager.NativeFieldInfoPtr_m_freeIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr, "m_freeIds");
				ThreadLocal<T>.IdManager.NativeMethodInfoPtr_GetId_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr, 100668016);
				ThreadLocal<T>.IdManager.NativeMethodInfoPtr_ReturnId_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr, 100668017);
				ThreadLocal<T>.IdManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>.IdManager>.NativeClassPtr, 100668018);
			}

			// Token: 0x06001F3B RID: 7995 RVA: 0x0000215C File Offset: 0x0000035C
			public IdManager(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005DD RID: 1501
			// (get) Token: 0x06001F3C RID: 7996 RVA: 0x000B7D44 File Offset: 0x000B5F44
			// (set) Token: 0x06001F3D RID: 7997 RVA: 0x000B7D6C File Offset: 0x000B5F6C
			public unsafe int m_nextIdToTry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.IdManager.NativeFieldInfoPtr_m_nextIdToTry);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.IdManager.NativeFieldInfoPtr_m_nextIdToTry)) = value;
				}
			}

			// Token: 0x170005DE RID: 1502
			// (get) Token: 0x06001F3E RID: 7998 RVA: 0x000B7D90 File Offset: 0x000B5F90
			// (set) Token: 0x06001F3F RID: 7999 RVA: 0x000B7DC4 File Offset: 0x000B5FC4
			public unsafe List<bool> m_freeIds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.IdManager.NativeFieldInfoPtr_m_freeIds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.IdManager.NativeFieldInfoPtr_m_freeIds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E02 RID: 7682
			private static readonly IntPtr NativeFieldInfoPtr_m_nextIdToTry;

			// Token: 0x04001E03 RID: 7683
			private static readonly IntPtr NativeFieldInfoPtr_m_freeIds;

			// Token: 0x04001E04 RID: 7684
			private static readonly IntPtr NativeMethodInfoPtr_GetId_Internal_Int32_0;

			// Token: 0x04001E05 RID: 7685
			private static readonly IntPtr NativeMethodInfoPtr_ReturnId_Internal_Void_Int32_0;

			// Token: 0x04001E06 RID: 7686
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000281 RID: 641
		public class FinalizationHelper : Object
		{
			// Token: 0x06001F40 RID: 8000 RVA: 0x000B7DEC File Offset: 0x000B5FEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FinalizationHelper(Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> slotArray, bool trackAllValues)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadLocal<T>.FinalizationHelper>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(slotArray);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackAllValues;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadLocal<T>.FinalizationHelper.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F41 RID: 8001 RVA: 0x000B7E64 File Offset: 0x000B6064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291147, XrefRangeEnd = 1291171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe void Finalize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThreadLocal<T>.FinalizationHelper.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F42 RID: 8002 RVA: 0x000B7EB4 File Offset: 0x000B60B4
			// Note: this type is marked as 'beforefieldinit'.
			static FinalizationHelper()
			{
				Il2CppClassPointerStore<ThreadLocal<T>.FinalizationHelper>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadLocal<T>>.NativeClassPtr, "FinalizationHelper"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadLocal<T>.FinalizationHelper>.NativeClassPtr);
				ThreadLocal<T>.FinalizationHelper.NativeFieldInfoPtr_SlotArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.FinalizationHelper>.NativeClassPtr, "SlotArray");
				ThreadLocal<T>.FinalizationHelper.NativeFieldInfoPtr_m_trackAllValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadLocal<T>.FinalizationHelper>.NativeClassPtr, "m_trackAllValues");
				ThreadLocal<T>.FinalizationHelper.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>.FinalizationHelper>.NativeClassPtr, 100668019);
				ThreadLocal<T>.FinalizationHelper.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadLocal<T>.FinalizationHelper>.NativeClassPtr, 100668020);
			}

			// Token: 0x06001F43 RID: 8003 RVA: 0x0000215C File Offset: 0x0000035C
			public FinalizationHelper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005DF RID: 1503
			// (get) Token: 0x06001F44 RID: 8004 RVA: 0x000B7F6C File Offset: 0x000B616C
			// (set) Token: 0x06001F45 RID: 8005 RVA: 0x000B7FA0 File Offset: 0x000B61A0
			public unsafe Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile> SlotArray
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.FinalizationHelper.NativeFieldInfoPtr_SlotArray);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ThreadLocal<T>.LinkedSlotVolatile>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.FinalizationHelper.NativeFieldInfoPtr_SlotArray), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005E0 RID: 1504
			// (get) Token: 0x06001F46 RID: 8006 RVA: 0x000B7FC8 File Offset: 0x000B61C8
			// (set) Token: 0x06001F47 RID: 8007 RVA: 0x000B7FF0 File Offset: 0x000B61F0
			public unsafe bool m_trackAllValues
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.FinalizationHelper.NativeFieldInfoPtr_m_trackAllValues);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadLocal<T>.FinalizationHelper.NativeFieldInfoPtr_m_trackAllValues)) = value;
				}
			}

			// Token: 0x04001E07 RID: 7687
			private static readonly IntPtr NativeFieldInfoPtr_SlotArray;

			// Token: 0x04001E08 RID: 7688
			private static readonly IntPtr NativeFieldInfoPtr_m_trackAllValues;

			// Token: 0x04001E09 RID: 7689
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_LinkedSlotVolatile_T_Boolean_0;

			// Token: 0x04001E0A RID: 7690
			private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
		}
	}
}
