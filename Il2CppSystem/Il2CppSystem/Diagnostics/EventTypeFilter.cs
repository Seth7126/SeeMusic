using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000103 RID: 259
	public class EventTypeFilter : TraceFilter
	{
		// Token: 0x06000DDD RID: 3549 RVA: 0x0004778C File Offset: 0x0004598C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578143, XrefRangeEnd = 578144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventTypeFilter(SourceLevels level)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventTypeFilter.NativeMethodInfoPtr__ctor_Public_Void_SourceLevels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x000477EC File Offset: 0x000459EC
		[CallerCount(0)]
		public unsafe override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, Il2CppReferenceArray<Object> args, Object data1, Il2CppReferenceArray<Object> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(formatOrMessage);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data1);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventTypeFilter.NativeMethodInfoPtr_ShouldTrace_Public_Virtual_Boolean_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x000478FC File Offset: 0x00045AFC
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x0004794C File Offset: 0x00045B4C
		public unsafe SourceLevels EventType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventTypeFilter.NativeMethodInfoPtr_get_EventType_Public_get_SourceLevels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventTypeFilter.NativeMethodInfoPtr_set_EventType_Public_set_Void_SourceLevels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x000479A0 File Offset: 0x00045BA0
		// Note: this type is marked as 'beforefieldinit'.
		static EventTypeFilter()
		{
			Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EventTypeFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr);
			EventTypeFilter.NativeFieldInfoPtr_level = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr, "level");
			EventTypeFilter.NativeMethodInfoPtr__ctor_Public_Void_SourceLevels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr, 100664981);
			EventTypeFilter.NativeMethodInfoPtr_ShouldTrace_Public_Virtual_Boolean_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr, 100664982);
			EventTypeFilter.NativeMethodInfoPtr_get_EventType_Public_get_SourceLevels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr, 100664983);
			EventTypeFilter.NativeMethodInfoPtr_set_EventType_Public_set_Void_SourceLevels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventTypeFilter>.NativeClassPtr, 100664984);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x00047A34 File Offset: 0x00045C34
		public EventTypeFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00047A40 File Offset: 0x00045C40
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00047A68 File Offset: 0x00045C68
		public unsafe SourceLevels level
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventTypeFilter.NativeFieldInfoPtr_level);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventTypeFilter.NativeFieldInfoPtr_level)) = value;
			}
		}

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeFieldInfoPtr_level;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SourceLevels_0;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeMethodInfoPtr_ShouldTrace_Public_Virtual_Boolean_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeMethodInfoPtr_get_EventType_Public_get_SourceLevels_0;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeMethodInfoPtr_set_EventType_Public_set_Void_SourceLevels_0;
	}
}
