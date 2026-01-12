using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006AB RID: 1707
	[Serializable]
	public class StackTrace : Object
	{
		// Token: 0x06005310 RID: 21264 RVA: 0x001C0390 File Offset: 0x001BE590
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355917, RefRangeEnd = 1355918, XrefRangeStart = 1355915, XrefRangeEnd = 1355917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackTrace()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackTrace>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005311 RID: 21265 RVA: 0x001C03DC File Offset: 0x001BE5DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355920, RefRangeEnd = 1355921, XrefRangeStart = 1355918, XrefRangeEnd = 1355920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackTrace(bool fNeedFileInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackTrace>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNeedFileInfo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005312 RID: 21266 RVA: 0x001C043C File Offset: 0x001BE63C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1355923, RefRangeEnd = 1355926, XrefRangeStart = 1355921, XrefRangeEnd = 1355923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackTrace(int skipFrames, bool fNeedFileInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackTrace>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skipFrames;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNeedFileInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005313 RID: 21267 RVA: 0x001C04AC File Offset: 0x001BE6AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1355958, RefRangeEnd = 1355961, XrefRangeStart = 1355926, XrefRangeEnd = 1355958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void init_frames(int skipFrames, bool fNeedFileInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skipFrames;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNeedFileInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr_init_frames_Private_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x001C0514 File Offset: 0x001BE714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355961, XrefRangeEnd = 1355962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<StackFrame> get_trace(Exception e, int skipFrames, bool fNeedFileInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipFrames;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNeedFileInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr_get_trace_Private_Static_Il2CppReferenceArray_1_StackFrame_Exception_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StackFrame>>(intPtr3) : null;
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x001C0598 File Offset: 0x001BE798
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1355973, RefRangeEnd = 1355976, XrefRangeStart = 1355962, XrefRangeEnd = 1355973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackTrace(Exception e, bool fNeedFileInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackTrace>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNeedFileInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Exception_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x001C0610 File Offset: 0x001BE810
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1355995, RefRangeEnd = 1355997, XrefRangeStart = 1355976, XrefRangeEnd = 1355995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackTrace(Exception e, int skipFrames, bool fNeedFileInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackTrace>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipFrames;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNeedFileInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Exception_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x06005317 RID: 21271 RVA: 0x001C0698 File Offset: 0x001BE898
		public unsafe virtual int FrameCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackTrace.NativeMethodInfoPtr_get_FrameCount_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005318 RID: 21272 RVA: 0x001C06F4 File Offset: 0x001BE8F4
		[CallerCount(0)]
		public unsafe virtual StackFrame GetFrame(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackTrace.NativeMethodInfoPtr_GetFrame_Public_Virtual_New_StackFrame_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StackFrame>(intPtr3) : null;
			}
		}

		// Token: 0x06005319 RID: 21273 RVA: 0x001C0768 File Offset: 0x001BE968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355997, XrefRangeEnd = 1356014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppReferenceArray<StackFrame> GetFrames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackTrace.NativeMethodInfoPtr_GetFrames_Public_Virtual_New_Il2CppReferenceArray_1_StackFrame_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StackFrame>>(intPtr3) : null;
		}

		// Token: 0x0600531A RID: 21274 RVA: 0x001C07CC File Offset: 0x001BE9CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1356026, RefRangeEnd = 1356027, XrefRangeStart = 1356014, XrefRangeEnd = 1356026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAotId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr_GetAotId_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600531B RID: 21275 RVA: 0x001C0808 File Offset: 0x001BEA08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1356083, RefRangeEnd = 1356085, XrefRangeStart = 1356027, XrefRangeEnd = 1356083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddFrames(StringBuilder sb, bool separator, out bool isAsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr_AddFrames_Private_Boolean_StringBuilder_Boolean_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600531C RID: 21276 RVA: 0x001C0898 File Offset: 0x001BEA98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1356106, RefRangeEnd = 1356107, XrefRangeStart = 1356085, XrefRangeEnd = 1356106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetFullNameForStackTrace(StringBuilder sb, MethodBase mi, bool needsNewLine, out bool skipped, out bool isAsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsNewLine;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &skipped;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr_GetFullNameForStackTrace_Private_Void_StringBuilder_MethodBase_Boolean_byref_Boolean_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600531D RID: 21277 RVA: 0x001C0944 File Offset: 0x001BEB44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356107, XrefRangeEnd = 1356139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConvertAsyncStateMachineMethod(ref MethodBase method, ref Type declaringType)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(method);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(declaringType);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr_ConvertAsyncStateMachineMethod_Private_Static_Void_byref_MethodBase_byref_Type_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			method = ((intPtr5 == 0) ? null : new MethodBase(intPtr5));
			IntPtr intPtr6 = intPtr2;
			declaringType = ((intPtr6 == 0) ? null : new Type(intPtr6));
		}

		// Token: 0x0600531E RID: 21278 RVA: 0x001C09E8 File Offset: 0x001BEBE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356139, XrefRangeEnd = 1356155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackTrace.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600531F RID: 21279 RVA: 0x001C0A40 File Offset: 0x001BEC40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 862521, RefRangeEnd = 862523, XrefRangeStart = 862521, XrefRangeEnd = 862523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(StackTrace.TraceFormat traceFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceFormat;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTrace.NativeMethodInfoPtr_ToString_Internal_String_TraceFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005320 RID: 21280 RVA: 0x001C0AA0 File Offset: 0x001BECA0
		// Note: this type is marked as 'beforefieldinit'.
		static StackTrace()
		{
			Il2CppClassPointerStore<StackTrace>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "StackTrace");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackTrace>.NativeClassPtr);
			StackTrace.NativeFieldInfoPtr_METHODS_TO_SKIP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, "METHODS_TO_SKIP");
			StackTrace.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, "prefix");
			StackTrace.NativeFieldInfoPtr_frames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, "frames");
			StackTrace.NativeFieldInfoPtr_captured_traces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, "captured_traces");
			StackTrace.NativeFieldInfoPtr_debug_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, "debug_info");
			StackTrace.NativeFieldInfoPtr_isAotidSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, "isAotidSet");
			StackTrace.NativeFieldInfoPtr_aotid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, "aotid");
			StackTrace.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674333);
			StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674334);
			StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674335);
			StackTrace.NativeMethodInfoPtr_init_frames_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674336);
			StackTrace.NativeMethodInfoPtr_get_trace_Private_Static_Il2CppReferenceArray_1_StackFrame_Exception_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674337);
			StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Exception_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674338);
			StackTrace.NativeMethodInfoPtr__ctor_Public_Void_Exception_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674339);
			StackTrace.NativeMethodInfoPtr_get_FrameCount_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674340);
			StackTrace.NativeMethodInfoPtr_GetFrame_Public_Virtual_New_StackFrame_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674341);
			StackTrace.NativeMethodInfoPtr_GetFrames_Public_Virtual_New_Il2CppReferenceArray_1_StackFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674342);
			StackTrace.NativeMethodInfoPtr_GetAotId_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674343);
			StackTrace.NativeMethodInfoPtr_AddFrames_Private_Boolean_StringBuilder_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674344);
			StackTrace.NativeMethodInfoPtr_GetFullNameForStackTrace_Private_Void_StringBuilder_MethodBase_Boolean_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674345);
			StackTrace.NativeMethodInfoPtr_ConvertAsyncStateMachineMethod_Private_Static_Void_byref_MethodBase_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674346);
			StackTrace.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674347);
			StackTrace.NativeMethodInfoPtr_ToString_Internal_String_TraceFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTrace>.NativeClassPtr, 100674348);
		}

		// Token: 0x06005321 RID: 21281 RVA: 0x0000215C File Offset: 0x0000035C
		public StackTrace(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06005322 RID: 21282 RVA: 0x001C0C9C File Offset: 0x001BEE9C
		// (set) Token: 0x06005323 RID: 21283 RVA: 0x001C0CBA File Offset: 0x001BEEBA
		public unsafe static int METHODS_TO_SKIP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StackTrace.NativeFieldInfoPtr_METHODS_TO_SKIP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StackTrace.NativeFieldInfoPtr_METHODS_TO_SKIP, (void*)(&value));
			}
		}

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x06005324 RID: 21284 RVA: 0x001C0CCC File Offset: 0x001BEECC
		// (set) Token: 0x06005325 RID: 21285 RVA: 0x001C0CEC File Offset: 0x001BEEEC
		public unsafe static string prefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StackTrace.NativeFieldInfoPtr_prefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StackTrace.NativeFieldInfoPtr_prefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x06005326 RID: 21286 RVA: 0x001C0D04 File Offset: 0x001BEF04
		// (set) Token: 0x06005327 RID: 21287 RVA: 0x001C0D38 File Offset: 0x001BEF38
		public unsafe Il2CppReferenceArray<StackFrame> frames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackTrace.NativeFieldInfoPtr_frames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StackFrame>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackTrace.NativeFieldInfoPtr_frames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x06005328 RID: 21288 RVA: 0x001C0D60 File Offset: 0x001BEF60
		// (set) Token: 0x06005329 RID: 21289 RVA: 0x001C0D94 File Offset: 0x001BEF94
		public unsafe Il2CppReferenceArray<StackTrace> captured_traces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackTrace.NativeFieldInfoPtr_captured_traces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StackTrace>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackTrace.NativeFieldInfoPtr_captured_traces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x0600532A RID: 21290 RVA: 0x001C0DBC File Offset: 0x001BEFBC
		// (set) Token: 0x0600532B RID: 21291 RVA: 0x001C0DE4 File Offset: 0x001BEFE4
		public unsafe bool debug_info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackTrace.NativeFieldInfoPtr_debug_info);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackTrace.NativeFieldInfoPtr_debug_info)) = value;
			}
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x0600532C RID: 21292 RVA: 0x001C0E08 File Offset: 0x001BF008
		// (set) Token: 0x0600532D RID: 21293 RVA: 0x001C0E26 File Offset: 0x001BF026
		public unsafe static bool isAotidSet
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(StackTrace.NativeFieldInfoPtr_isAotidSet, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StackTrace.NativeFieldInfoPtr_isAotidSet, (void*)(&value));
			}
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x0600532E RID: 21294 RVA: 0x001C0E38 File Offset: 0x001BF038
		// (set) Token: 0x0600532F RID: 21295 RVA: 0x001C0E58 File Offset: 0x001BF058
		public unsafe static string aotid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StackTrace.NativeFieldInfoPtr_aotid, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StackTrace.NativeFieldInfoPtr_aotid, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004636 RID: 17974
		private static readonly IntPtr NativeFieldInfoPtr_METHODS_TO_SKIP;

		// Token: 0x04004637 RID: 17975
		private static readonly IntPtr NativeFieldInfoPtr_prefix;

		// Token: 0x04004638 RID: 17976
		private static readonly IntPtr NativeFieldInfoPtr_frames;

		// Token: 0x04004639 RID: 17977
		private static readonly IntPtr NativeFieldInfoPtr_captured_traces;

		// Token: 0x0400463A RID: 17978
		private static readonly IntPtr NativeFieldInfoPtr_debug_info;

		// Token: 0x0400463B RID: 17979
		private static readonly IntPtr NativeFieldInfoPtr_isAotidSet;

		// Token: 0x0400463C RID: 17980
		private static readonly IntPtr NativeFieldInfoPtr_aotid;

		// Token: 0x0400463D RID: 17981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400463E RID: 17982
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400463F RID: 17983
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0;

		// Token: 0x04004640 RID: 17984
		private static readonly IntPtr NativeMethodInfoPtr_init_frames_Private_Void_Int32_Boolean_0;

		// Token: 0x04004641 RID: 17985
		private static readonly IntPtr NativeMethodInfoPtr_get_trace_Private_Static_Il2CppReferenceArray_1_StackFrame_Exception_Int32_Boolean_0;

		// Token: 0x04004642 RID: 17986
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Exception_Boolean_0;

		// Token: 0x04004643 RID: 17987
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Exception_Int32_Boolean_0;

		// Token: 0x04004644 RID: 17988
		private static readonly IntPtr NativeMethodInfoPtr_get_FrameCount_Public_Virtual_New_get_Int32_0;

		// Token: 0x04004645 RID: 17989
		private static readonly IntPtr NativeMethodInfoPtr_GetFrame_Public_Virtual_New_StackFrame_Int32_0;

		// Token: 0x04004646 RID: 17990
		private static readonly IntPtr NativeMethodInfoPtr_GetFrames_Public_Virtual_New_Il2CppReferenceArray_1_StackFrame_0;

		// Token: 0x04004647 RID: 17991
		private static readonly IntPtr NativeMethodInfoPtr_GetAotId_Private_Static_String_0;

		// Token: 0x04004648 RID: 17992
		private static readonly IntPtr NativeMethodInfoPtr_AddFrames_Private_Boolean_StringBuilder_Boolean_byref_Boolean_0;

		// Token: 0x04004649 RID: 17993
		private static readonly IntPtr NativeMethodInfoPtr_GetFullNameForStackTrace_Private_Void_StringBuilder_MethodBase_Boolean_byref_Boolean_byref_Boolean_0;

		// Token: 0x0400464A RID: 17994
		private static readonly IntPtr NativeMethodInfoPtr_ConvertAsyncStateMachineMethod_Private_Static_Void_byref_MethodBase_byref_Type_0;

		// Token: 0x0400464B RID: 17995
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400464C RID: 17996
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_String_TraceFormat_0;

		// Token: 0x020006AC RID: 1708
		public enum TraceFormat
		{
			// Token: 0x0400464E RID: 17998
			Normal,
			// Token: 0x0400464F RID: 17999
			TrailingNewLine,
			// Token: 0x04004650 RID: 18000
			NoResourceLookup
		}
	}
}
