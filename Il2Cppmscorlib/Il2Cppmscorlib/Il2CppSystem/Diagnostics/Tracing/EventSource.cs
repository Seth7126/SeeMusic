using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Diagnostics.Tracing
{
	// Token: 0x020006B4 RID: 1716
	public class EventSource : Object
	{
		// Token: 0x06005349 RID: 21321 RVA: 0x001C14D0 File Offset: 0x001BF6D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1356170, RefRangeEnd = 1356174, XrefRangeStart = 1356166, XrefRangeEnd = 1356170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventSource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600534A RID: 21322 RVA: 0x001C151C File Offset: 0x001BF71C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventSource(string eventSourceName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventSource>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(eventSourceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600534B RID: 21323 RVA: 0x001C1580 File Offset: 0x001BF780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356174, XrefRangeEnd = 1356176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventSource(Guid eventSourceGuid, string eventSourceName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventSource>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventSourceGuid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(eventSourceName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr__ctor_Internal_Void_Guid_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600534C RID: 21324 RVA: 0x001C15F8 File Offset: 0x001BF7F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventSource.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170014E4 RID: 5348
		// (set) Token: 0x0600534D RID: 21325 RVA: 0x001C1648 File Offset: 0x001BF848
		public unsafe string Name
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_set_Name_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x001C16A4 File Offset: 0x001BF8A4
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_IsEnabled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600534F RID: 21327 RVA: 0x001C16F4 File Offset: 0x001BF8F4
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEnabled(EventLevel level, EventKeywords keywords)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keywords;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_IsEnabled_Public_Boolean_EventLevel_EventKeywords_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005350 RID: 21328 RVA: 0x001C176C File Offset: 0x001BF96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356176, XrefRangeEnd = 1356180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005351 RID: 21329 RVA: 0x001C17B0 File Offset: 0x001BF9B0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005352 RID: 21330 RVA: 0x001C1810 File Offset: 0x001BFA10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356180, XrefRangeEnd = 1356188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, int arg1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005353 RID: 21331 RVA: 0x001C1878 File Offset: 0x001BFA78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1356197, RefRangeEnd = 1356198, XrefRangeStart = 1356188, XrefRangeEnd = 1356197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, string arg1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005354 RID: 21332 RVA: 0x001C18E4 File Offset: 0x001BFAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356198, XrefRangeEnd = 1356210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, int arg1, int arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005355 RID: 21333 RVA: 0x001C1960 File Offset: 0x001BFB60
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1356226, RefRangeEnd = 1356231, XrefRangeStart = 1356210, XrefRangeEnd = 1356226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, int arg1, int arg2, int arg3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005356 RID: 21334 RVA: 0x001C19F0 File Offset: 0x001BFBF0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1356239, RefRangeEnd = 1356257, XrefRangeStart = 1356231, XrefRangeEnd = 1356239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, long arg1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005357 RID: 21335 RVA: 0x001C1A58 File Offset: 0x001BFC58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1356267, RefRangeEnd = 1356268, XrefRangeStart = 1356257, XrefRangeEnd = 1356267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, long arg1, string arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int64_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005358 RID: 21336 RVA: 0x001C1AD8 File Offset: 0x001BFCD8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005359 RID: 21337 RVA: 0x001C1B5C File Offset: 0x001BFD5C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1356285, RefRangeEnd = 1356299, XrefRangeStart = 1356268, XrefRangeEnd = 1356285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, string arg1, string arg2, string arg3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600535A RID: 21338 RVA: 0x001C1BF8 File Offset: 0x001BFDF8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEventCore(int eventId, int eventDataCount, EventSource.EventData* data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventDataCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.NativeMethodInfoPtr_WriteEventCore_Protected_Void_Int32_Int32_ptr_EventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600535B RID: 21339 RVA: 0x001C1C77 File Offset: 0x001BFE77
		public void WriteEvent(int eventId, params Object[] args)
		{
			this.WriteEvent(eventId, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600535C RID: 21340 RVA: 0x001C1C8C File Offset: 0x001BFE8C
		// Note: this type is marked as 'beforefieldinit'.
		static EventSource()
		{
			Il2CppClassPointerStore<EventSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics.Tracing", "EventSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventSource>.NativeClassPtr);
			EventSource.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSource>.NativeClassPtr, "<Name>k__BackingField");
			EventSource.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674357);
			EventSource.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674358);
			EventSource.NativeMethodInfoPtr__ctor_Internal_Void_Guid_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674359);
			EventSource.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674360);
			EventSource.NativeMethodInfoPtr_set_Name_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674361);
			EventSource.NativeMethodInfoPtr_IsEnabled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674362);
			EventSource.NativeMethodInfoPtr_IsEnabled_Public_Boolean_EventLevel_EventKeywords_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674363);
			EventSource.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674364);
			EventSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674365);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674366);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674367);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674368);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674369);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674370);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674371);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674372);
			EventSource.NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674373);
			EventSource.NativeMethodInfoPtr_WriteEventCore_Protected_Void_Int32_Int32_ptr_EventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource>.NativeClassPtr, 100674374);
		}

		// Token: 0x0600535D RID: 21341 RVA: 0x0000215C File Offset: 0x0000035C
		public EventSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x0600535E RID: 21342 RVA: 0x001C1E38 File Offset: 0x001C0038
		// (set) Token: 0x0600535F RID: 21343 RVA: 0x001C1E61 File Offset: 0x001C0061
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSource.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSource.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004680 RID: 18048
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04004681 RID: 18049
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04004682 RID: 18050
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004683 RID: 18051
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Guid_String_0;

		// Token: 0x04004684 RID: 18052
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04004685 RID: 18053
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Private_set_Void_String_0;

		// Token: 0x04004686 RID: 18054
		private static readonly IntPtr NativeMethodInfoPtr_IsEnabled_Public_Boolean_0;

		// Token: 0x04004687 RID: 18055
		private static readonly IntPtr NativeMethodInfoPtr_IsEnabled_Public_Boolean_EventLevel_EventKeywords_0;

		// Token: 0x04004688 RID: 18056
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04004689 RID: 18057
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400468A RID: 18058
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_0;

		// Token: 0x0400468B RID: 18059
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_String_0;

		// Token: 0x0400468C RID: 18060
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_Int32_0;

		// Token: 0x0400468D RID: 18061
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400468E RID: 18062
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int64_0;

		// Token: 0x0400468F RID: 18063
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Int64_String_0;

		// Token: 0x04004690 RID: 18064
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04004691 RID: 18065
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Protected_Void_Int32_String_String_String_0;

		// Token: 0x04004692 RID: 18066
		private static readonly IntPtr NativeMethodInfoPtr_WriteEventCore_Protected_Void_Int32_Int32_ptr_EventData_0;

		// Token: 0x020006B5 RID: 1717
		[StructLayout(2)]
		public struct EventData
		{
			// Token: 0x170014E5 RID: 5349
			// (set) Token: 0x06005360 RID: 21344 RVA: 0x001C1E88 File Offset: 0x001C0088
			public unsafe IntPtr DataPointer
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.EventData.NativeMethodInfoPtr_set_DataPointer_Public_set_Void_IntPtr_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170014E6 RID: 5350
			// (set) Token: 0x06005361 RID: 21345 RVA: 0x001C1ED0 File Offset: 0x001C00D0
			public unsafe int Size
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.EventData.NativeMethodInfoPtr_set_Size_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170014E7 RID: 5351
			// (set) Token: 0x06005362 RID: 21346 RVA: 0x001C1F18 File Offset: 0x001C0118
			public unsafe int Reserved
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 172974, RefRangeEnd = 172985, XrefRangeStart = 172974, XrefRangeEnd = 172985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSource.EventData.NativeMethodInfoPtr_set_Reserved_Internal_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06005363 RID: 21347 RVA: 0x001C1F60 File Offset: 0x001C0160
			// Note: this type is marked as 'beforefieldinit'.
			static EventData()
			{
				Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventSource>.NativeClassPtr, "EventData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr);
				EventSource.EventData.NativeFieldInfoPtr_field_Private_IntPtr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr, "<DataPointer>k__BackingField");
				EventSource.EventData.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr, "<Size>k__BackingField");
				EventSource.EventData.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr, "<Reserved>k__BackingField");
				EventSource.EventData.NativeMethodInfoPtr_set_DataPointer_Public_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr, 100674375);
				EventSource.EventData.NativeMethodInfoPtr_set_Size_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr, 100674376);
				EventSource.EventData.NativeMethodInfoPtr_set_Reserved_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr, 100674377);
			}

			// Token: 0x06005364 RID: 21348 RVA: 0x001C2003 File Offset: 0x001C0203
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EventSource.EventData>.NativeClassPtr, ref this));
			}

			// Token: 0x04004693 RID: 18067
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_IntPtr_0;

			// Token: 0x04004694 RID: 18068
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04004695 RID: 18069
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04004696 RID: 18070
			private static readonly IntPtr NativeMethodInfoPtr_set_DataPointer_Public_set_Void_IntPtr_0;

			// Token: 0x04004697 RID: 18071
			private static readonly IntPtr NativeMethodInfoPtr_set_Size_Public_set_Void_Int32_0;

			// Token: 0x04004698 RID: 18072
			private static readonly IntPtr NativeMethodInfoPtr_set_Reserved_Internal_set_Void_Int32_0;

			// Token: 0x04004699 RID: 18073
			[FieldOffset(0)]
			public IntPtr field_Private_IntPtr_0;

			// Token: 0x0400469A RID: 18074
			[FieldOffset(8)]
			public int field_Private_Int32_0;

			// Token: 0x0400469B RID: 18075
			[FieldOffset(12)]
			public int field_Private_Int32_1;
		}
	}
}
