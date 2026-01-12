using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006AA RID: 1706
	[Serializable]
	public class StackFrame : Object
	{
		// Token: 0x060052EC RID: 21228 RVA: 0x001BF908 File Offset: 0x001BDB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355866, XrefRangeEnd = 1355867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skip;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needFileInfo;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &iloffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &native_offset;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &line;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &column;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StackFrame.NativeMethodInfoPtr_get_frame_info_Private_Static_Boolean_Int32_Boolean_byref_MethodBase_byref_Int32_byref_Int32_byref_String_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			method = ((intPtr5 == 0) ? null : new MethodBase(intPtr5));
			file = IL2CPP.Il2CppStringToManaged(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060052ED RID: 21229 RVA: 0x001BFA14 File Offset: 0x001BDC14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355867, XrefRangeEnd = 1355869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackFrame()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackFrame>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrame.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x001BFA60 File Offset: 0x001BDC60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355871, RefRangeEnd = 1355872, XrefRangeStart = 1355869, XrefRangeEnd = 1355871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackFrame(int skipFrames, bool fNeedFileInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackFrame>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skipFrames;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNeedFileInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrame.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x001BFAD0 File Offset: 0x001BDCD0
		[CallerCount(0)]
		public unsafe virtual int GetFileLineNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackFrame.NativeMethodInfoPtr_GetFileLineNumber_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x001BFB2C File Offset: 0x001BDD2C
		[CallerCount(0)]
		public unsafe virtual int GetFileColumnNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackFrame.NativeMethodInfoPtr_GetFileColumnNumber_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060052F1 RID: 21233 RVA: 0x001BFB88 File Offset: 0x001BDD88
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetFileName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackFrame.NativeMethodInfoPtr_GetFileName_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060052F2 RID: 21234 RVA: 0x001BFBE0 File Offset: 0x001BDDE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1355875, RefRangeEnd = 1355877, XrefRangeStart = 1355872, XrefRangeEnd = 1355875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetSecureFileName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrame.NativeMethodInfoPtr_GetSecureFileName_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060052F3 RID: 21235 RVA: 0x001BFC2C File Offset: 0x001BDE2C
		[CallerCount(0)]
		public unsafe virtual int GetILOffset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackFrame.NativeMethodInfoPtr_GetILOffset_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060052F4 RID: 21236 RVA: 0x001BFC88 File Offset: 0x001BDE88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual MethodBase GetMethod()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackFrame.NativeMethodInfoPtr_GetMethod_Public_Virtual_New_MethodBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x060052F5 RID: 21237 RVA: 0x001BFCEC File Offset: 0x001BDEEC
		[CallerCount(0)]
		public unsafe virtual int GetNativeOffset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackFrame.NativeMethodInfoPtr_GetNativeOffset_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x001BFD48 File Offset: 0x001BDF48
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetMethodAddress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrame.NativeMethodInfoPtr_GetMethodAddress_Internal_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x001BFD98 File Offset: 0x001BDF98
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint GetMethodIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrame.NativeMethodInfoPtr_GetMethodIndex_Internal_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x001BFDE8 File Offset: 0x001BDFE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetInternalMethodName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrame.NativeMethodInfoPtr_GetInternalMethodName_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060052F9 RID: 21241 RVA: 0x001BFE34 File Offset: 0x001BE034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355877, XrefRangeEnd = 1355915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StackFrame.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060052FA RID: 21242 RVA: 0x001BFE8C File Offset: 0x001BE08C
		// Note: this type is marked as 'beforefieldinit'.
		static StackFrame()
		{
			Il2CppClassPointerStore<StackFrame>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "StackFrame");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackFrame>.NativeClassPtr);
			StackFrame.NativeFieldInfoPtr_OFFSET_UNKNOWN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "OFFSET_UNKNOWN");
			StackFrame.NativeFieldInfoPtr_ilOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "ilOffset");
			StackFrame.NativeFieldInfoPtr_nativeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "nativeOffset");
			StackFrame.NativeFieldInfoPtr_methodAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "methodAddress");
			StackFrame.NativeFieldInfoPtr_methodIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "methodIndex");
			StackFrame.NativeFieldInfoPtr_methodBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "methodBase");
			StackFrame.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "fileName");
			StackFrame.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "lineNumber");
			StackFrame.NativeFieldInfoPtr_columnNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "columnNumber");
			StackFrame.NativeFieldInfoPtr_internalMethodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, "internalMethodName");
			StackFrame.NativeMethodInfoPtr_get_frame_info_Private_Static_Boolean_Int32_Boolean_byref_MethodBase_byref_Int32_byref_Int32_byref_String_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674319);
			StackFrame.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674320);
			StackFrame.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674321);
			StackFrame.NativeMethodInfoPtr_GetFileLineNumber_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674322);
			StackFrame.NativeMethodInfoPtr_GetFileColumnNumber_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674323);
			StackFrame.NativeMethodInfoPtr_GetFileName_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674324);
			StackFrame.NativeMethodInfoPtr_GetSecureFileName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674325);
			StackFrame.NativeMethodInfoPtr_GetILOffset_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674326);
			StackFrame.NativeMethodInfoPtr_GetMethod_Public_Virtual_New_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674327);
			StackFrame.NativeMethodInfoPtr_GetNativeOffset_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674328);
			StackFrame.NativeMethodInfoPtr_GetMethodAddress_Internal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674329);
			StackFrame.NativeMethodInfoPtr_GetMethodIndex_Internal_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674330);
			StackFrame.NativeMethodInfoPtr_GetInternalMethodName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674331);
			StackFrame.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrame>.NativeClassPtr, 100674332);
		}

		// Token: 0x060052FB RID: 21243 RVA: 0x0000215C File Offset: 0x0000035C
		public StackFrame(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x060052FC RID: 21244 RVA: 0x001C009C File Offset: 0x001BE29C
		// (set) Token: 0x060052FD RID: 21245 RVA: 0x001C00BA File Offset: 0x001BE2BA
		public unsafe static int OFFSET_UNKNOWN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StackFrame.NativeFieldInfoPtr_OFFSET_UNKNOWN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StackFrame.NativeFieldInfoPtr_OFFSET_UNKNOWN, (void*)(&value));
			}
		}

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x060052FE RID: 21246 RVA: 0x001C00CC File Offset: 0x001BE2CC
		// (set) Token: 0x060052FF RID: 21247 RVA: 0x001C00F4 File Offset: 0x001BE2F4
		public unsafe int ilOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_ilOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_ilOffset)) = value;
			}
		}

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x06005300 RID: 21248 RVA: 0x001C0118 File Offset: 0x001BE318
		// (set) Token: 0x06005301 RID: 21249 RVA: 0x001C0140 File Offset: 0x001BE340
		public unsafe int nativeOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_nativeOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_nativeOffset)) = value;
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06005302 RID: 21250 RVA: 0x001C0164 File Offset: 0x001BE364
		// (set) Token: 0x06005303 RID: 21251 RVA: 0x001C018C File Offset: 0x001BE38C
		public unsafe long methodAddress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_methodAddress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_methodAddress)) = value;
			}
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06005304 RID: 21252 RVA: 0x001C01B0 File Offset: 0x001BE3B0
		// (set) Token: 0x06005305 RID: 21253 RVA: 0x001C01D8 File Offset: 0x001BE3D8
		public unsafe uint methodIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_methodIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_methodIndex)) = value;
			}
		}

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06005306 RID: 21254 RVA: 0x001C01FC File Offset: 0x001BE3FC
		// (set) Token: 0x06005307 RID: 21255 RVA: 0x001C0230 File Offset: 0x001BE430
		public unsafe MethodBase methodBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_methodBase);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_methodBase), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06005308 RID: 21256 RVA: 0x001C0258 File Offset: 0x001BE458
		// (set) Token: 0x06005309 RID: 21257 RVA: 0x001C0281 File Offset: 0x001BE481
		public unsafe string fileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_fileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x0600530A RID: 21258 RVA: 0x001C02A8 File Offset: 0x001BE4A8
		// (set) Token: 0x0600530B RID: 21259 RVA: 0x001C02D0 File Offset: 0x001BE4D0
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x0600530C RID: 21260 RVA: 0x001C02F4 File Offset: 0x001BE4F4
		// (set) Token: 0x0600530D RID: 21261 RVA: 0x001C031C File Offset: 0x001BE51C
		public unsafe int columnNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_columnNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_columnNumber)) = value;
			}
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x001C0340 File Offset: 0x001BE540
		// (set) Token: 0x0600530F RID: 21263 RVA: 0x001C0369 File Offset: 0x001BE569
		public unsafe string internalMethodName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_internalMethodName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackFrame.NativeFieldInfoPtr_internalMethodName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400461E RID: 17950
		private static readonly IntPtr NativeFieldInfoPtr_OFFSET_UNKNOWN;

		// Token: 0x0400461F RID: 17951
		private static readonly IntPtr NativeFieldInfoPtr_ilOffset;

		// Token: 0x04004620 RID: 17952
		private static readonly IntPtr NativeFieldInfoPtr_nativeOffset;

		// Token: 0x04004621 RID: 17953
		private static readonly IntPtr NativeFieldInfoPtr_methodAddress;

		// Token: 0x04004622 RID: 17954
		private static readonly IntPtr NativeFieldInfoPtr_methodIndex;

		// Token: 0x04004623 RID: 17955
		private static readonly IntPtr NativeFieldInfoPtr_methodBase;

		// Token: 0x04004624 RID: 17956
		private static readonly IntPtr NativeFieldInfoPtr_fileName;

		// Token: 0x04004625 RID: 17957
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x04004626 RID: 17958
		private static readonly IntPtr NativeFieldInfoPtr_columnNumber;

		// Token: 0x04004627 RID: 17959
		private static readonly IntPtr NativeFieldInfoPtr_internalMethodName;

		// Token: 0x04004628 RID: 17960
		private static readonly IntPtr NativeMethodInfoPtr_get_frame_info_Private_Static_Boolean_Int32_Boolean_byref_MethodBase_byref_Int32_byref_Int32_byref_String_byref_Int32_byref_Int32_0;

		// Token: 0x04004629 RID: 17961
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400462A RID: 17962
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0;

		// Token: 0x0400462B RID: 17963
		private static readonly IntPtr NativeMethodInfoPtr_GetFileLineNumber_Public_Virtual_New_Int32_0;

		// Token: 0x0400462C RID: 17964
		private static readonly IntPtr NativeMethodInfoPtr_GetFileColumnNumber_Public_Virtual_New_Int32_0;

		// Token: 0x0400462D RID: 17965
		private static readonly IntPtr NativeMethodInfoPtr_GetFileName_Public_Virtual_New_String_0;

		// Token: 0x0400462E RID: 17966
		private static readonly IntPtr NativeMethodInfoPtr_GetSecureFileName_Internal_String_0;

		// Token: 0x0400462F RID: 17967
		private static readonly IntPtr NativeMethodInfoPtr_GetILOffset_Public_Virtual_New_Int32_0;

		// Token: 0x04004630 RID: 17968
		private static readonly IntPtr NativeMethodInfoPtr_GetMethod_Public_Virtual_New_MethodBase_0;

		// Token: 0x04004631 RID: 17969
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeOffset_Public_Virtual_New_Int32_0;

		// Token: 0x04004632 RID: 17970
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodAddress_Internal_Int64_0;

		// Token: 0x04004633 RID: 17971
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodIndex_Internal_UInt32_0;

		// Token: 0x04004634 RID: 17972
		private static readonly IntPtr NativeMethodInfoPtr_GetInternalMethodName_Internal_String_0;

		// Token: 0x04004635 RID: 17973
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
