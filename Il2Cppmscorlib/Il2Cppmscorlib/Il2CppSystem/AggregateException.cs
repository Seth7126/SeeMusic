using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020000BB RID: 187
	[Serializable]
	public class AggregateException : Exception
	{
		// Token: 0x060007E6 RID: 2022 RVA: 0x0002FA20 File Offset: 0x0002DC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216831, XrefRangeEnd = 1216850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002FA6C File Offset: 0x0002DC6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1216864, RefRangeEnd = 1216867, XrefRangeStart = 1216850, XrefRangeEnd = 1216864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(IEnumerable<Exception> innerExceptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerExceptions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0002FAD0 File Offset: 0x0002DCD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1216870, RefRangeEnd = 1216872, XrefRangeStart = 1216867, XrefRangeEnd = 1216870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(Il2CppReferenceArray<Exception> innerExceptions = null)
		{
			if (innerExceptions == null)
			{
				innerExceptions = new Il2CppReferenceArray<Exception>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerExceptions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002FB48 File Offset: 0x0002DD48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216872, XrefRangeEnd = 1216884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(string message, IEnumerable<Exception> innerExceptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerExceptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Public_Void_String_IEnumerable_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002FBC4 File Offset: 0x0002DDC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216884, XrefRangeEnd = 1216885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(string message, Il2CppReferenceArray<Exception> innerExceptions = null)
		{
			if (innerExceptions == null)
			{
				innerExceptions = new Il2CppReferenceArray<Exception>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerExceptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0002FC54 File Offset: 0x0002DE54
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1216931, RefRangeEnd = 1216936, XrefRangeStart = 1216885, XrefRangeEnd = 1216931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(string message, IList<Exception> innerExceptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerExceptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Private_Void_String_IList_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0002FCD0 File Offset: 0x0002DED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216936, XrefRangeEnd = 1216950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(IEnumerable<ExceptionDispatchInfo> innerExceptionInfos)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerExceptionInfos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Internal_Void_IEnumerable_1_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0002FD34 File Offset: 0x0002DF34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1216962, RefRangeEnd = 1216963, XrefRangeStart = 1216950, XrefRangeEnd = 1216962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(string message, IEnumerable<ExceptionDispatchInfo> innerExceptionInfos)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerExceptionInfos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Internal_Void_String_IEnumerable_1_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0002FDB0 File Offset: 0x0002DFB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1217011, RefRangeEnd = 1217013, XrefRangeStart = 1216963, XrefRangeEnd = 1217011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(string message, IList<ExceptionDispatchInfo> innerExceptionInfos)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerExceptionInfos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Private_Void_String_IList_1_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0002FE2C File Offset: 0x0002E02C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1217013, XrefRangeEnd = 1217051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002FEAC File Offset: 0x0002E0AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1217051, XrefRangeEnd = 1217070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AggregateException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0002FF30 File Offset: 0x0002E130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1217070, XrefRangeEnd = 1217075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Exception GetBaseException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AggregateException.NativeMethodInfoPtr_GetBaseException_Public_Virtual_Exception_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0002FF94 File Offset: 0x0002E194
		public unsafe ReadOnlyCollection<Exception> InnerExceptions
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr_get_InnerExceptions_Public_get_ReadOnlyCollection_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Exception>>(intPtr3) : null;
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002FFEC File Offset: 0x0002E1EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1217113, RefRangeEnd = 1217115, XrefRangeStart = 1217075, XrefRangeEnd = 1217113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException Flatten()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateException.NativeMethodInfoPtr_Flatten_Public_AggregateException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateException>(intPtr3) : null;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00030044 File Offset: 0x0002E244
		public unsafe override string Message
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1217115, XrefRangeEnd = 1217136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AggregateException.NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0003009C File Offset: 0x0002E29C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1217136, XrefRangeEnd = 1217170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AggregateException.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x000300F2 File Offset: 0x0002E2F2
		public AggregateException(params Exception[] innerExceptions)
			: this(new Il2CppReferenceArray<Exception>(innerExceptions))
		{
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00030103 File Offset: 0x0002E303
		public AggregateException(string message, params Exception[] innerExceptions)
			: this(message, new Il2CppReferenceArray<Exception>(innerExceptions))
		{
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00030118 File Offset: 0x0002E318
		// Note: this type is marked as 'beforefieldinit'.
		static AggregateException()
		{
			Il2CppClassPointerStore<AggregateException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AggregateException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AggregateException>.NativeClassPtr);
			AggregateException.NativeFieldInfoPtr_m_innerExceptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, "m_innerExceptions");
			AggregateException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664340);
			AggregateException.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664341);
			AggregateException.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664342);
			AggregateException.NativeMethodInfoPtr__ctor_Public_Void_String_IEnumerable_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664343);
			AggregateException.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664344);
			AggregateException.NativeMethodInfoPtr__ctor_Private_Void_String_IList_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664345);
			AggregateException.NativeMethodInfoPtr__ctor_Internal_Void_IEnumerable_1_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664346);
			AggregateException.NativeMethodInfoPtr__ctor_Internal_Void_String_IEnumerable_1_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664347);
			AggregateException.NativeMethodInfoPtr__ctor_Private_Void_String_IList_1_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664348);
			AggregateException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664349);
			AggregateException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664350);
			AggregateException.NativeMethodInfoPtr_GetBaseException_Public_Virtual_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664351);
			AggregateException.NativeMethodInfoPtr_get_InnerExceptions_Public_get_ReadOnlyCollection_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664352);
			AggregateException.NativeMethodInfoPtr_Flatten_Public_AggregateException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664353);
			AggregateException.NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664354);
			AggregateException.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateException>.NativeClassPtr, 100664355);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0003029C File Offset: 0x0002E49C
		public AggregateException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x000302A8 File Offset: 0x0002E4A8
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x000302DC File Offset: 0x0002E4DC
		public unsafe ReadOnlyCollection<Exception> m_innerExceptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateException.NativeFieldInfoPtr_m_innerExceptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Exception>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateException.NativeFieldInfoPtr_m_innerExceptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400073A RID: 1850
		private static readonly IntPtr NativeFieldInfoPtr_m_innerExceptions;

		// Token: 0x0400073B RID: 1851
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400073C RID: 1852
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Exception_0;

		// Token: 0x0400073D RID: 1853
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Exception_0;

		// Token: 0x0400073E RID: 1854
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_IEnumerable_1_Exception_0;

		// Token: 0x0400073F RID: 1855
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Exception_0;

		// Token: 0x04000740 RID: 1856
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_IList_1_Exception_0;

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IEnumerable_1_ExceptionDispatchInfo_0;

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_IEnumerable_1_ExceptionDispatchInfo_0;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_IList_1_ExceptionDispatchInfo_0;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseException_Public_Virtual_Exception_0;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr_get_InnerExceptions_Public_get_ReadOnlyCollection_1_Exception_0;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr_Flatten_Public_AggregateException_0;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
