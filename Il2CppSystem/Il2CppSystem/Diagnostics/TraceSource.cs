using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.Specialized;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000114 RID: 276
	public class TraceSource : Object
	{
		// Token: 0x06000F3C RID: 3900 RVA: 0x0004F3CC File Offset: 0x0004D5CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581112, XrefRangeEnd = 581113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TraceSource(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TraceSource>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0004F430 File Offset: 0x0004D630
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 581135, RefRangeEnd = 581136, XrefRangeStart = 581113, XrefRangeEnd = 581135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TraceSource(string name, SourceLevels defaultLevel)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TraceSource>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr__ctor_Public_Void_String_SourceLevels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0004F4A8 File Offset: 0x0004D6A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 581199, RefRangeEnd = 581201, XrefRangeStart = 581136, XrefRangeEnd = 581199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _pruneCachedTraceSources()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr__pruneCachedTraceSources_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0004F4DC File Offset: 0x0004D6DC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 581211, RefRangeEnd = 581223, XrefRangeStart = 581201, XrefRangeEnd = 581211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0004F520 File Offset: 0x0004D720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 581254, RefRangeEnd = 581255, XrefRangeStart = 581223, XrefRangeEnd = 581254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoConfigInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_NoConfigInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0004F564 File Offset: 0x0004D764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581255, XrefRangeEnd = 581284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0004F5A8 File Offset: 0x0004D7A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581284, XrefRangeEnd = 581338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_Flush_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0004F5EC File Offset: 0x0004D7EC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStringArray GetSupportedAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TraceSource.NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_New_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0004F650 File Offset: 0x0004D850
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 581363, RefRangeEnd = 581364, XrefRangeStart = 581338, XrefRangeEnd = 581363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RefreshAll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_RefreshAll_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x0004F684 File Offset: 0x0004D884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581364, XrefRangeEnd = 581366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Refresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_Refresh_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0004F6C8 File Offset: 0x0004D8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581366, XrefRangeEnd = 581405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceEvent(TraceEventType eventType, int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0004F730 File Offset: 0x0004D930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581405, XrefRangeEnd = 581444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceEvent(TraceEventType eventType, int id, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0004F7B0 File Offset: 0x0004D9B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581444, XrefRangeEnd = 581483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceEvent(TraceEventType eventType, int id, string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0004F85C File Offset: 0x0004DA5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581483, XrefRangeEnd = 581522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceData(TraceEventType eventType, int id, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceData_Public_Void_TraceEventType_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0004F8DC File Offset: 0x0004DADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581522, XrefRangeEnd = 581561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceData(TraceEventType eventType, int id, Il2CppReferenceArray<Object> data = null)
		{
			if (data == null)
			{
				data = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceData_Public_Void_TraceEventType_Int32_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x0004F970 File Offset: 0x0004DB70
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceInformation(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceInformation_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0004F9CC File Offset: 0x0004DBCC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceInformation(string format, Il2CppReferenceArray<Object> args = null)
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
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceInformation_Public_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0004FA54 File Offset: 0x0004DC54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581561, XrefRangeEnd = 581598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TraceTransfer(int id, string message, Guid relatedActivityId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relatedActivityId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_TraceTransfer_Public_Void_Int32_String_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0004FAD4 File Offset: 0x0004DCD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581598, XrefRangeEnd = 581610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateSwitch(string typename, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_CreateSwitch_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0004FB48 File Offset: 0x0004DD48
		public unsafe StringDictionary Attributes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581610, XrefRangeEnd = 581616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_get_Attributes_Public_get_StringDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x0004FBA0 File Offset: 0x0004DDA0
		public unsafe string Name
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 581617, RefRangeEnd = 581623, XrefRangeStart = 581616, XrefRangeEnd = 581617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0004FBEC File Offset: 0x0004DDEC
		public unsafe TraceListenerCollection Listeners
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581623, XrefRangeEnd = 581625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_get_Listeners_Public_get_TraceListenerCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TraceListenerCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x0004FC44 File Offset: 0x0004DE44
		// (set) Token: 0x06000F53 RID: 3923 RVA: 0x0004FC9C File Offset: 0x0004DE9C
		public unsafe SourceSwitch Switch
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581625, XrefRangeEnd = 581627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_get_Switch_Public_get_SourceSwitch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SourceSwitch>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581627, XrefRangeEnd = 581637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceSource.NativeMethodInfoPtr_set_Switch_Public_set_Void_SourceSwitch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0004FCF5 File Offset: 0x0004DEF5
		public void TraceEvent(TraceEventType eventType, int id, string format, params Object[] args)
		{
			this.TraceEvent(eventType, id, format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0004FD12 File Offset: 0x0004DF12
		public void TraceData(TraceEventType eventType, int id, params Object[] data)
		{
			this.TraceData(eventType, id, new Il2CppReferenceArray<Object>(data));
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0004FD2B File Offset: 0x0004DF2B
		public void TraceInformation(string format, params Object[] args)
		{
			this.TraceInformation(format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x0004FD40 File Offset: 0x0004DF40
		// Note: this type is marked as 'beforefieldinit'.
		static TraceSource()
		{
			Il2CppClassPointerStore<TraceSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "TraceSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TraceSource>.NativeClassPtr);
			TraceSource.NativeFieldInfoPtr_tracesources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "tracesources");
			TraceSource.NativeFieldInfoPtr_s_LastCollectionCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "s_LastCollectionCount");
			TraceSource.NativeFieldInfoPtr_internalSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "internalSwitch");
			TraceSource.NativeFieldInfoPtr_listeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "listeners");
			TraceSource.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "attributes");
			TraceSource.NativeFieldInfoPtr_switchLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "switchLevel");
			TraceSource.NativeFieldInfoPtr_sourceName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "sourceName");
			TraceSource.NativeFieldInfoPtr__initCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, "_initCalled");
			TraceSource.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665216);
			TraceSource.NativeMethodInfoPtr__ctor_Public_Void_String_SourceLevels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665217);
			TraceSource.NativeMethodInfoPtr__pruneCachedTraceSources_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665218);
			TraceSource.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665219);
			TraceSource.NativeMethodInfoPtr_NoConfigInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665220);
			TraceSource.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665221);
			TraceSource.NativeMethodInfoPtr_Flush_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665222);
			TraceSource.NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_New_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665223);
			TraceSource.NativeMethodInfoPtr_RefreshAll_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665224);
			TraceSource.NativeMethodInfoPtr_Refresh_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665225);
			TraceSource.NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665226);
			TraceSource.NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665227);
			TraceSource.NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665228);
			TraceSource.NativeMethodInfoPtr_TraceData_Public_Void_TraceEventType_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665229);
			TraceSource.NativeMethodInfoPtr_TraceData_Public_Void_TraceEventType_Int32_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665230);
			TraceSource.NativeMethodInfoPtr_TraceInformation_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665231);
			TraceSource.NativeMethodInfoPtr_TraceInformation_Public_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665232);
			TraceSource.NativeMethodInfoPtr_TraceTransfer_Public_Void_Int32_String_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665233);
			TraceSource.NativeMethodInfoPtr_CreateSwitch_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665234);
			TraceSource.NativeMethodInfoPtr_get_Attributes_Public_get_StringDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665235);
			TraceSource.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665236);
			TraceSource.NativeMethodInfoPtr_get_Listeners_Public_get_TraceListenerCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665237);
			TraceSource.NativeMethodInfoPtr_get_Switch_Public_get_SourceSwitch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665238);
			TraceSource.NativeMethodInfoPtr_set_Switch_Public_set_Void_SourceSwitch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceSource>.NativeClassPtr, 100665239);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x0000257C File Offset: 0x0000077C
		public TraceSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x0004FFF0 File Offset: 0x0004E1F0
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x0005001B File Offset: 0x0004E21B
		public unsafe static List<WeakReference> tracesources
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TraceSource.NativeFieldInfoPtr_tracesources, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WeakReference>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceSource.NativeFieldInfoPtr_tracesources, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00050030 File Offset: 0x0004E230
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x0005004E File Offset: 0x0004E24E
		public unsafe static int s_LastCollectionCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TraceSource.NativeFieldInfoPtr_s_LastCollectionCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceSource.NativeFieldInfoPtr_s_LastCollectionCount, (void*)(&value));
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x00050060 File Offset: 0x0004E260
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x00050094 File Offset: 0x0004E294
		public unsafe SourceSwitch internalSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_internalSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SourceSwitch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_internalSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x000500BC File Offset: 0x0004E2BC
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x000500F0 File Offset: 0x0004E2F0
		public unsafe TraceListenerCollection listeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_listeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TraceListenerCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_listeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00050118 File Offset: 0x0004E318
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x0005014C File Offset: 0x0004E34C
		public unsafe StringDictionary attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x00050174 File Offset: 0x0004E374
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0005019C File Offset: 0x0004E39C
		public unsafe SourceLevels switchLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_switchLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_switchLevel)) = value;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x000501C0 File Offset: 0x0004E3C0
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x000501E9 File Offset: 0x0004E3E9
		public unsafe string sourceName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_sourceName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr_sourceName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x00050210 File Offset: 0x0004E410
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x00050238 File Offset: 0x0004E438
		public unsafe bool _initCalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr__initCalled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceSource.NativeFieldInfoPtr__initCalled)) = value;
			}
		}

		// Token: 0x04000C01 RID: 3073
		private static readonly IntPtr NativeFieldInfoPtr_tracesources;

		// Token: 0x04000C02 RID: 3074
		private static readonly IntPtr NativeFieldInfoPtr_s_LastCollectionCount;

		// Token: 0x04000C03 RID: 3075
		private static readonly IntPtr NativeFieldInfoPtr_internalSwitch;

		// Token: 0x04000C04 RID: 3076
		private static readonly IntPtr NativeFieldInfoPtr_listeners;

		// Token: 0x04000C05 RID: 3077
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x04000C06 RID: 3078
		private static readonly IntPtr NativeFieldInfoPtr_switchLevel;

		// Token: 0x04000C07 RID: 3079
		private static readonly IntPtr NativeFieldInfoPtr_sourceName;

		// Token: 0x04000C08 RID: 3080
		private static readonly IntPtr NativeFieldInfoPtr__initCalled;

		// Token: 0x04000C09 RID: 3081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000C0A RID: 3082
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SourceLevels_0;

		// Token: 0x04000C0B RID: 3083
		private static readonly IntPtr NativeMethodInfoPtr__pruneCachedTraceSources_Private_Static_Void_0;

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeMethodInfoPtr_NoConfigInit_Private_Void_0;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Void_0;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_New_Il2CppStringArray_0;

		// Token: 0x04000C11 RID: 3089
		private static readonly IntPtr NativeMethodInfoPtr_RefreshAll_Internal_Static_Void_0;

		// Token: 0x04000C12 RID: 3090
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Internal_Void_0;

		// Token: 0x04000C13 RID: 3091
		private static readonly IntPtr NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_0;

		// Token: 0x04000C14 RID: 3092
		private static readonly IntPtr NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_String_0;

		// Token: 0x04000C15 RID: 3093
		private static readonly IntPtr NativeMethodInfoPtr_TraceEvent_Public_Void_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000C16 RID: 3094
		private static readonly IntPtr NativeMethodInfoPtr_TraceData_Public_Void_TraceEventType_Int32_Object_0;

		// Token: 0x04000C17 RID: 3095
		private static readonly IntPtr NativeMethodInfoPtr_TraceData_Public_Void_TraceEventType_Int32_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000C18 RID: 3096
		private static readonly IntPtr NativeMethodInfoPtr_TraceInformation_Public_Void_String_0;

		// Token: 0x04000C19 RID: 3097
		private static readonly IntPtr NativeMethodInfoPtr_TraceInformation_Public_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000C1A RID: 3098
		private static readonly IntPtr NativeMethodInfoPtr_TraceTransfer_Public_Void_Int32_String_Guid_0;

		// Token: 0x04000C1B RID: 3099
		private static readonly IntPtr NativeMethodInfoPtr_CreateSwitch_Private_Void_String_String_0;

		// Token: 0x04000C1C RID: 3100
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_get_StringDictionary_0;

		// Token: 0x04000C1D RID: 3101
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000C1E RID: 3102
		private static readonly IntPtr NativeMethodInfoPtr_get_Listeners_Public_get_TraceListenerCollection_0;

		// Token: 0x04000C1F RID: 3103
		private static readonly IntPtr NativeMethodInfoPtr_get_Switch_Public_get_SourceSwitch_0;

		// Token: 0x04000C20 RID: 3104
		private static readonly IntPtr NativeMethodInfoPtr_set_Switch_Public_set_Void_SourceSwitch_0;
	}
}
