using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020001E1 RID: 481
	[Serializable]
	public class Exception : Object
	{
		// Token: 0x060016F1 RID: 5873 RVA: 0x0008D584 File Offset: 0x0008B784
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1278355, RefRangeEnd = 1278358, XrefRangeStart = 1278346, XrefRangeEnd = 1278355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x0008D5C8 File Offset: 0x0008B7C8
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 1278360, RefRangeEnd = 1278446, XrefRangeStart = 1278358, XrefRangeEnd = 1278360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Exception>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x0008D614 File Offset: 0x0008B814
		[CallerCount(92)]
		[CachedScanResults(RefRangeStart = 1278449, RefRangeEnd = 1278541, XrefRangeStart = 1278446, XrefRangeEnd = 1278449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Exception>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x0008D678 File Offset: 0x0008B878
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1278545, RefRangeEnd = 1278572, XrefRangeStart = 1278541, XrefRangeEnd = 1278545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception(string message, Exception innerException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Exception>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x0008D6F4 File Offset: 0x0008B8F4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1278644, RefRangeEnd = 1278672, XrefRangeStart = 1278572, XrefRangeEnd = 1278644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Exception>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060016F6 RID: 5878 RVA: 0x0008D774 File Offset: 0x0008B974
		public unsafe virtual string Message
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1278683, RefRangeEnd = 1278697, XrefRangeStart = 1278672, XrefRangeEnd = 1278683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Exception.NativeMethodInfoPtr_get_Message_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060016F7 RID: 5879 RVA: 0x0008D7CC File Offset: 0x0008B9CC
		public unsafe virtual IDictionary Data
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278697, XrefRangeEnd = 1278702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Exception.NativeMethodInfoPtr_get_Data_Public_Virtual_New_get_IDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x0008D830 File Offset: 0x0008BA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278702, XrefRangeEnd = 1278704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetClassName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_GetClassName_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x0008D87C File Offset: 0x0008BA7C
		[CallerCount(0)]
		public unsafe virtual Exception GetBaseException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Exception.NativeMethodInfoPtr_GetBaseException_Public_Virtual_New_Exception_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060016FA RID: 5882 RVA: 0x0008D8E0 File Offset: 0x0008BAE0
		public unsafe virtual Exception InnerException
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_get_InnerException_Public_Virtual_Final_New_get_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x0008D938 File Offset: 0x0008BB38
		public unsafe virtual string StackTrace
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1278706, RefRangeEnd = 1278707, XrefRangeStart = 1278704, XrefRangeEnd = 1278706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Exception.NativeMethodInfoPtr_get_StackTrace_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x0008D990 File Offset: 0x0008BB90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278707, XrefRangeEnd = 1278709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStackTrace(bool needFileInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needFileInfo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_GetStackTrace_Private_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x0008D9F0 File Offset: 0x0008BBF0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 54229, RefRangeEnd = 54245, XrefRangeStart = 54229, XrefRangeEnd = 54245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetErrorCode(int hr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_SetErrorCode_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x0008DA44 File Offset: 0x0008BC44
		public unsafe virtual string Source
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278709, XrefRangeEnd = 1278715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Exception.NativeMethodInfoPtr_get_Source_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x0008DA9C File Offset: 0x0008BC9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1278725, RefRangeEnd = 1278728, XrefRangeStart = 1278715, XrefRangeEnd = 1278725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Exception.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x0008DAF4 File Offset: 0x0008BCF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1278767, RefRangeEnd = 1278769, XrefRangeStart = 1278728, XrefRangeEnd = 1278767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(bool needFileLineInfo, bool needMessage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needFileLineInfo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needMessage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_ToString_Private_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x0008DB64 File Offset: 0x0008BD64
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1278844, RefRangeEnd = 1278869, XrefRangeStart = 1278769, XrefRangeEnd = 1278844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Exception.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0008DBE8 File Offset: 0x0008BDE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278869, XrefRangeEnd = 1278877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x0008DC48 File Offset: 0x0008BE48
		[CallerCount(0)]
		public unsafe string StripFileInfo(string stackTrace, bool isRemoteStackTrace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stackTrace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRemoteStackTrace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_StripFileInfo_Private_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x0008DCC0 File Offset: 0x0008BEC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1278889, RefRangeEnd = 1278890, XrefRangeStart = 1278877, XrefRangeEnd = 1278889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreExceptionDispatchInfo(ExceptionDispatchInfo exceptionDispatchInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionDispatchInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_RestoreExceptionDispatchInfo_Internal_Void_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x0008DD1C File Offset: 0x0008BF1C
		// (set) Token: 0x06001706 RID: 5894 RVA: 0x0008DD6C File Offset: 0x0008BF6C
		public unsafe int HResult
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_get_HResult_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 54229, RefRangeEnd = 54245, XrefRangeStart = 54229, XrefRangeEnd = 54245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_set_HResult_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x0008DDC0 File Offset: 0x0008BFC0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1246046, RefRangeEnd = 1246058, XrefRangeStart = 1246046, XrefRangeEnd = 1246058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe virtual Type GetIl2CppType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_GetIl2CppType_Public_Virtual_Final_New_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x0008DE18 File Offset: 0x0008C018
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1278895, RefRangeEnd = 1278897, XrefRangeStart = 1278890, XrefRangeEnd = 1278895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessageFromNativeResources(Exception.ExceptionMessageKind kind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_GetMessageFromNativeResources_Internal_Static_String_ExceptionMessageKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x0008DE68 File Offset: 0x0008C068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1278908, RefRangeEnd = 1278909, XrefRangeStart = 1278897, XrefRangeEnd = 1278908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception FixRemotingException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_FixRemotingException_Internal_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0008DEC0 File Offset: 0x0008C0C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1278910, RefRangeEnd = 1278911, XrefRangeStart = 1278909, XrefRangeEnd = 1278910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReportUnhandledException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Exception.NativeMethodInfoPtr_ReportUnhandledException_Internal_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x0008DF0C File Offset: 0x0008C10C
		// Note: this type is marked as 'beforefieldinit'.
		static Exception()
		{
			Il2CppClassPointerStore<Exception>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Exception");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Exception>.NativeClassPtr);
			Exception.NativeFieldInfoPtr_s_EDILock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "s_EDILock");
			Exception.NativeFieldInfoPtr__className = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_className");
			Exception.NativeFieldInfoPtr__message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_message");
			Exception.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_data");
			Exception.NativeFieldInfoPtr__innerException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_innerException");
			Exception.NativeFieldInfoPtr__helpURL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_helpURL");
			Exception.NativeFieldInfoPtr__stackTrace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_stackTrace");
			Exception.NativeFieldInfoPtr__stackTraceString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_stackTraceString");
			Exception.NativeFieldInfoPtr__remoteStackTraceString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_remoteStackTraceString");
			Exception.NativeFieldInfoPtr__remoteStackIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_remoteStackIndex");
			Exception.NativeFieldInfoPtr__dynamicMethods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_dynamicMethods");
			Exception.NativeFieldInfoPtr__HResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_HResult");
			Exception.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_source");
			Exception.NativeFieldInfoPtr__safeSerializationManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_safeSerializationManager");
			Exception.NativeFieldInfoPtr_captured_traces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "captured_traces");
			Exception.NativeFieldInfoPtr_native_trace_ips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "native_trace_ips");
			Exception.NativeFieldInfoPtr_caught_in_unmanaged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "caught_in_unmanaged");
			Exception.NativeFieldInfoPtr__COMPlusExceptionCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Exception>.NativeClassPtr, "_COMPlusExceptionCode");
			Exception.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666933);
			Exception.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666934);
			Exception.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666935);
			Exception.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666936);
			Exception.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666937);
			Exception.NativeMethodInfoPtr_get_Message_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666938);
			Exception.NativeMethodInfoPtr_get_Data_Public_Virtual_New_get_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666939);
			Exception.NativeMethodInfoPtr_GetClassName_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666940);
			Exception.NativeMethodInfoPtr_GetBaseException_Public_Virtual_New_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666941);
			Exception.NativeMethodInfoPtr_get_InnerException_Public_Virtual_Final_New_get_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666942);
			Exception.NativeMethodInfoPtr_get_StackTrace_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666943);
			Exception.NativeMethodInfoPtr_GetStackTrace_Private_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666944);
			Exception.NativeMethodInfoPtr_SetErrorCode_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666945);
			Exception.NativeMethodInfoPtr_get_Source_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666946);
			Exception.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666947);
			Exception.NativeMethodInfoPtr_ToString_Private_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666948);
			Exception.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666949);
			Exception.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666950);
			Exception.NativeMethodInfoPtr_StripFileInfo_Private_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666951);
			Exception.NativeMethodInfoPtr_RestoreExceptionDispatchInfo_Internal_Void_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666952);
			Exception.NativeMethodInfoPtr_get_HResult_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666953);
			Exception.NativeMethodInfoPtr_set_HResult_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666954);
			Exception.NativeMethodInfoPtr_GetIl2CppType_Public_Virtual_Final_New_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666955);
			Exception.NativeMethodInfoPtr_GetMessageFromNativeResources_Internal_Static_String_ExceptionMessageKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666956);
			Exception.NativeMethodInfoPtr_FixRemotingException_Internal_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666957);
			Exception.NativeMethodInfoPtr_ReportUnhandledException_Internal_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Exception>.NativeClassPtr, 100666958);
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0000215C File Offset: 0x0000035C
		public Exception(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600170D RID: 5901 RVA: 0x0008E2AC File Offset: 0x0008C4AC
		// (set) Token: 0x0600170E RID: 5902 RVA: 0x0008E2D7 File Offset: 0x0008C4D7
		public unsafe static Object s_EDILock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Exception.NativeFieldInfoPtr_s_EDILock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Exception.NativeFieldInfoPtr_s_EDILock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x0008E2EC File Offset: 0x0008C4EC
		// (set) Token: 0x06001710 RID: 5904 RVA: 0x0008E315 File Offset: 0x0008C515
		public unsafe string _className
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__className);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__className), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001711 RID: 5905 RVA: 0x0008E33C File Offset: 0x0008C53C
		// (set) Token: 0x06001712 RID: 5906 RVA: 0x0008E365 File Offset: 0x0008C565
		public unsafe string _message
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__message);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__message), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x0008E38C File Offset: 0x0008C58C
		// (set) Token: 0x06001714 RID: 5908 RVA: 0x0008E3C0 File Offset: 0x0008C5C0
		public unsafe IDictionary _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001715 RID: 5909 RVA: 0x0008E3E8 File Offset: 0x0008C5E8
		// (set) Token: 0x06001716 RID: 5910 RVA: 0x0008E41C File Offset: 0x0008C61C
		public unsafe Exception _innerException
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__innerException);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__innerException), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x0008E444 File Offset: 0x0008C644
		// (set) Token: 0x06001718 RID: 5912 RVA: 0x0008E46D File Offset: 0x0008C66D
		public unsafe string _helpURL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__helpURL);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__helpURL), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x0008E494 File Offset: 0x0008C694
		// (set) Token: 0x0600171A RID: 5914 RVA: 0x0008E4C8 File Offset: 0x0008C6C8
		public unsafe Object _stackTrace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__stackTrace);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__stackTrace), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x0008E4F0 File Offset: 0x0008C6F0
		// (set) Token: 0x0600171C RID: 5916 RVA: 0x0008E519 File Offset: 0x0008C719
		public unsafe string _stackTraceString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__stackTraceString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__stackTraceString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x0008E540 File Offset: 0x0008C740
		// (set) Token: 0x0600171E RID: 5918 RVA: 0x0008E569 File Offset: 0x0008C769
		public unsafe string _remoteStackTraceString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__remoteStackTraceString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__remoteStackTraceString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x0008E590 File Offset: 0x0008C790
		// (set) Token: 0x06001720 RID: 5920 RVA: 0x0008E5B8 File Offset: 0x0008C7B8
		public unsafe int _remoteStackIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__remoteStackIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__remoteStackIndex)) = value;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x0008E5DC File Offset: 0x0008C7DC
		// (set) Token: 0x06001722 RID: 5922 RVA: 0x0008E610 File Offset: 0x0008C810
		public unsafe Object _dynamicMethods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__dynamicMethods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__dynamicMethods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x0008E638 File Offset: 0x0008C838
		// (set) Token: 0x06001724 RID: 5924 RVA: 0x0008E660 File Offset: 0x0008C860
		public unsafe int _HResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__HResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__HResult)) = value;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001725 RID: 5925 RVA: 0x0008E684 File Offset: 0x0008C884
		// (set) Token: 0x06001726 RID: 5926 RVA: 0x0008E6AD File Offset: 0x0008C8AD
		public unsafe string _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__source);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__source), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x0008E6D4 File Offset: 0x0008C8D4
		// (set) Token: 0x06001728 RID: 5928 RVA: 0x0008E708 File Offset: 0x0008C908
		public unsafe SafeSerializationManager _safeSerializationManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__safeSerializationManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeSerializationManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr__safeSerializationManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001729 RID: 5929 RVA: 0x0008E730 File Offset: 0x0008C930
		// (set) Token: 0x0600172A RID: 5930 RVA: 0x0008E764 File Offset: 0x0008C964
		public unsafe Il2CppReferenceArray<StackTrace> captured_traces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr_captured_traces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StackTrace>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr_captured_traces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x0008E78C File Offset: 0x0008C98C
		// (set) Token: 0x0600172C RID: 5932 RVA: 0x0008E7C0 File Offset: 0x0008C9C0
		public unsafe Il2CppStructArray<IntPtr> native_trace_ips
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr_native_trace_ips);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<IntPtr>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr_native_trace_ips), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x0008E7E8 File Offset: 0x0008C9E8
		// (set) Token: 0x0600172E RID: 5934 RVA: 0x0008E810 File Offset: 0x0008CA10
		public unsafe int caught_in_unmanaged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr_caught_in_unmanaged);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Exception.NativeFieldInfoPtr_caught_in_unmanaged)) = value;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x0008E834 File Offset: 0x0008CA34
		// (set) Token: 0x06001730 RID: 5936 RVA: 0x0008E852 File Offset: 0x0008CA52
		public unsafe static int _COMPlusExceptionCode
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Exception.NativeFieldInfoPtr__COMPlusExceptionCode, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Exception.NativeFieldInfoPtr__COMPlusExceptionCode, (void*)(&value));
			}
		}

		// Token: 0x0400150E RID: 5390
		private static readonly IntPtr NativeFieldInfoPtr_s_EDILock;

		// Token: 0x0400150F RID: 5391
		private static readonly IntPtr NativeFieldInfoPtr__className;

		// Token: 0x04001510 RID: 5392
		private static readonly IntPtr NativeFieldInfoPtr__message;

		// Token: 0x04001511 RID: 5393
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x04001512 RID: 5394
		private static readonly IntPtr NativeFieldInfoPtr__innerException;

		// Token: 0x04001513 RID: 5395
		private static readonly IntPtr NativeFieldInfoPtr__helpURL;

		// Token: 0x04001514 RID: 5396
		private static readonly IntPtr NativeFieldInfoPtr__stackTrace;

		// Token: 0x04001515 RID: 5397
		private static readonly IntPtr NativeFieldInfoPtr__stackTraceString;

		// Token: 0x04001516 RID: 5398
		private static readonly IntPtr NativeFieldInfoPtr__remoteStackTraceString;

		// Token: 0x04001517 RID: 5399
		private static readonly IntPtr NativeFieldInfoPtr__remoteStackIndex;

		// Token: 0x04001518 RID: 5400
		private static readonly IntPtr NativeFieldInfoPtr__dynamicMethods;

		// Token: 0x04001519 RID: 5401
		private static readonly IntPtr NativeFieldInfoPtr__HResult;

		// Token: 0x0400151A RID: 5402
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x0400151B RID: 5403
		private static readonly IntPtr NativeFieldInfoPtr__safeSerializationManager;

		// Token: 0x0400151C RID: 5404
		private static readonly IntPtr NativeFieldInfoPtr_captured_traces;

		// Token: 0x0400151D RID: 5405
		private static readonly IntPtr NativeFieldInfoPtr_native_trace_ips;

		// Token: 0x0400151E RID: 5406
		private static readonly IntPtr NativeFieldInfoPtr_caught_in_unmanaged;

		// Token: 0x0400151F RID: 5407
		private static readonly IntPtr NativeFieldInfoPtr__COMPlusExceptionCode;

		// Token: 0x04001520 RID: 5408
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

		// Token: 0x04001521 RID: 5409
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001522 RID: 5410
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001523 RID: 5411
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;

		// Token: 0x04001524 RID: 5412
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001525 RID: 5413
		private static readonly IntPtr NativeMethodInfoPtr_get_Message_Public_Virtual_New_get_String_0;

		// Token: 0x04001526 RID: 5414
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_Virtual_New_get_IDictionary_0;

		// Token: 0x04001527 RID: 5415
		private static readonly IntPtr NativeMethodInfoPtr_GetClassName_Private_String_0;

		// Token: 0x04001528 RID: 5416
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseException_Public_Virtual_New_Exception_0;

		// Token: 0x04001529 RID: 5417
		private static readonly IntPtr NativeMethodInfoPtr_get_InnerException_Public_Virtual_Final_New_get_Exception_0;

		// Token: 0x0400152A RID: 5418
		private static readonly IntPtr NativeMethodInfoPtr_get_StackTrace_Public_Virtual_New_get_String_0;

		// Token: 0x0400152B RID: 5419
		private static readonly IntPtr NativeMethodInfoPtr_GetStackTrace_Private_String_Boolean_0;

		// Token: 0x0400152C RID: 5420
		private static readonly IntPtr NativeMethodInfoPtr_SetErrorCode_Internal_Void_Int32_0;

		// Token: 0x0400152D RID: 5421
		private static readonly IntPtr NativeMethodInfoPtr_get_Source_Public_Virtual_New_get_String_0;

		// Token: 0x0400152E RID: 5422
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400152F RID: 5423
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Private_String_Boolean_Boolean_0;

		// Token: 0x04001530 RID: 5424
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001531 RID: 5425
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0;

		// Token: 0x04001532 RID: 5426
		private static readonly IntPtr NativeMethodInfoPtr_StripFileInfo_Private_String_String_Boolean_0;

		// Token: 0x04001533 RID: 5427
		private static readonly IntPtr NativeMethodInfoPtr_RestoreExceptionDispatchInfo_Internal_Void_ExceptionDispatchInfo_0;

		// Token: 0x04001534 RID: 5428
		private static readonly IntPtr NativeMethodInfoPtr_get_HResult_Public_get_Int32_0;

		// Token: 0x04001535 RID: 5429
		private static readonly IntPtr NativeMethodInfoPtr_set_HResult_Protected_set_Void_Int32_0;

		// Token: 0x04001536 RID: 5430
		private static readonly IntPtr NativeMethodInfoPtr_GetIl2CppType_Public_Virtual_Final_New_Type_0;

		// Token: 0x04001537 RID: 5431
		private static readonly IntPtr NativeMethodInfoPtr_GetMessageFromNativeResources_Internal_Static_String_ExceptionMessageKind_0;

		// Token: 0x04001538 RID: 5432
		private static readonly IntPtr NativeMethodInfoPtr_FixRemotingException_Internal_Exception_0;

		// Token: 0x04001539 RID: 5433
		private static readonly IntPtr NativeMethodInfoPtr_ReportUnhandledException_Internal_Static_Void_Exception_0;

		// Token: 0x020001E2 RID: 482
		public enum ExceptionMessageKind
		{
			// Token: 0x0400153B RID: 5435
			ThreadAbort = 1,
			// Token: 0x0400153C RID: 5436
			ThreadInterrupted,
			// Token: 0x0400153D RID: 5437
			OutOfMemory
		}
	}
}
