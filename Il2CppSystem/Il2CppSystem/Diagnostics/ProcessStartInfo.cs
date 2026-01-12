using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Collections.Specialized;
using Il2CppSystem.Security;
using Il2CppSystem.Text;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000122 RID: 290
	public sealed class ProcessStartInfo : Object
	{
		// Token: 0x060010CB RID: 4299 RVA: 0x00056FF8 File Offset: 0x000551F8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 583058, RefRangeEnd = 583067, XrefRangeStart = 583057, XrefRangeEnd = 583058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessStartInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00057044 File Offset: 0x00055244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583067, XrefRangeEnd = 583074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessStartInfo(Process parent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr__ctor_Internal_Void_Process_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x000570A8 File Offset: 0x000552A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583074, XrefRangeEnd = 583076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessStartInfo(string fileName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0005710C File Offset: 0x0005530C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583076, XrefRangeEnd = 583079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessStartInfo(string fileName, string arguments)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00057188 File Offset: 0x00055388
		public unsafe Collection<string> ArgumentList
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 583086, RefRangeEnd = 583088, XrefRangeStart = 583079, XrefRangeEnd = 583086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_ArgumentList_Public_get_Collection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Collection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x000571E0 File Offset: 0x000553E0
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0005722C File Offset: 0x0005542C
		public unsafe string Verb
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583088, XrefRangeEnd = 583090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_Verb_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_Verb_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x00057288 File Offset: 0x00055488
		// (set) Token: 0x060010D3 RID: 4307 RVA: 0x000572D4 File Offset: 0x000554D4
		public unsafe string Arguments
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583090, XrefRangeEnd = 583092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_Arguments_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_Arguments_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x00057330 File Offset: 0x00055530
		// (set) Token: 0x060010D5 RID: 4309 RVA: 0x00057380 File Offset: 0x00055580
		public unsafe bool CreateNoWindow
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_CreateNoWindow_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_CreateNoWindow_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x000573D4 File Offset: 0x000555D4
		public unsafe StringDictionary EnvironmentVariables
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 583129, RefRangeEnd = 583131, XrefRangeStart = 583092, XrefRangeEnd = 583129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_EnvironmentVariables_Public_get_StringDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x0005742C File Offset: 0x0005562C
		public unsafe IDictionary<string, string> Environment
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583131, XrefRangeEnd = 583134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_Environment_Public_get_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060010D8 RID: 4312 RVA: 0x00057484 File Offset: 0x00055684
		// (set) Token: 0x060010D9 RID: 4313 RVA: 0x000574D4 File Offset: 0x000556D4
		public unsafe bool RedirectStandardInput
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardInput_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardInput_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x00057528 File Offset: 0x00055728
		// (set) Token: 0x060010DB RID: 4315 RVA: 0x00057578 File Offset: 0x00055778
		public unsafe bool RedirectStandardOutput
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardOutput_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardOutput_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x000575CC File Offset: 0x000557CC
		// (set) Token: 0x060010DD RID: 4317 RVA: 0x0005761C File Offset: 0x0005581C
		public unsafe bool RedirectStandardError
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardError_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardError_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x00057670 File Offset: 0x00055870
		// (set) Token: 0x060010DF RID: 4319 RVA: 0x000576C8 File Offset: 0x000558C8
		public unsafe Encoding StandardErrorEncoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_StandardErrorEncoding_Public_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_StandardErrorEncoding_Public_set_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x00057724 File Offset: 0x00055924
		// (set) Token: 0x060010E1 RID: 4321 RVA: 0x0005777C File Offset: 0x0005597C
		public unsafe Encoding StandardOutputEncoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_StandardOutputEncoding_Public_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_StandardOutputEncoding_Public_set_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x000577D8 File Offset: 0x000559D8
		// (set) Token: 0x060010E3 RID: 4323 RVA: 0x00057828 File Offset: 0x00055A28
		public unsafe bool UseShellExecute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_UseShellExecute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_UseShellExecute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x0005787C File Offset: 0x00055A7C
		// (set) Token: 0x060010E5 RID: 4325 RVA: 0x000578C8 File Offset: 0x00055AC8
		public unsafe string UserName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583134, XrefRangeEnd = 583136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_UserName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_UserName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x00057924 File Offset: 0x00055B24
		// (set) Token: 0x060010E7 RID: 4327 RVA: 0x0005797C File Offset: 0x00055B7C
		public unsafe SecureString Password
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_Password_Public_get_SecureString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecureString>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_Password_Public_set_Void_SecureString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x000579D8 File Offset: 0x00055BD8
		// (set) Token: 0x060010E9 RID: 4329 RVA: 0x00057A24 File Offset: 0x00055C24
		public unsafe string PasswordInClearText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_PasswordInClearText_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_PasswordInClearText_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x00057A80 File Offset: 0x00055C80
		// (set) Token: 0x060010EB RID: 4331 RVA: 0x00057ACC File Offset: 0x00055CCC
		public unsafe string Domain
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583136, XrefRangeEnd = 583138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_Domain_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_Domain_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x00057B28 File Offset: 0x00055D28
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x00057B78 File Offset: 0x00055D78
		public unsafe bool LoadUserProfile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_LoadUserProfile_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_LoadUserProfile_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x00057BCC File Offset: 0x00055DCC
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x00057C18 File Offset: 0x00055E18
		public unsafe string FileName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583138, XrefRangeEnd = 583140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_FileName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x00057C74 File Offset: 0x00055E74
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x00057CC0 File Offset: 0x00055EC0
		public unsafe string WorkingDirectory
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583140, XrefRangeEnd = 583142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_WorkingDirectory_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_WorkingDirectory_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x00057D1C File Offset: 0x00055F1C
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x00057D6C File Offset: 0x00055F6C
		public unsafe bool ErrorDialog
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_ErrorDialog_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_ErrorDialog_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x00057DC0 File Offset: 0x00055FC0
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x00057E10 File Offset: 0x00056010
		public unsafe IntPtr ErrorDialogParentHandle
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_ErrorDialogParentHandle_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_ErrorDialogParentHandle_Public_set_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x00057E64 File Offset: 0x00056064
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x00057EB4 File Offset: 0x000560B4
		public unsafe ProcessWindowStyle WindowStyle
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_WindowStyle_Public_get_ProcessWindowStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583142, XrefRangeEnd = 583155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_WindowStyle_Public_set_Void_ProcessWindowStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00057F08 File Offset: 0x00056108
		public unsafe bool HaveEnvVars
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_HaveEnvVars_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x00057F58 File Offset: 0x00056158
		// (set) Token: 0x060010FA RID: 4346 RVA: 0x00057FB0 File Offset: 0x000561B0
		public unsafe Encoding StandardInputEncoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_StandardInputEncoding_Public_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_set_StandardInputEncoding_Public_set_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0005800C File Offset: 0x0005620C
		public unsafe Il2CppStringArray Verbs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583155, XrefRangeEnd = 583159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessStartInfo.NativeMethodInfoPtr_get_Verbs_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x00058064 File Offset: 0x00056264
		// Note: this type is marked as 'beforefieldinit'.
		static ProcessStartInfo()
		{
			Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ProcessStartInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr);
			ProcessStartInfo.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "fileName");
			ProcessStartInfo.NativeFieldInfoPtr_arguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "arguments");
			ProcessStartInfo.NativeFieldInfoPtr_directory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "directory");
			ProcessStartInfo.NativeFieldInfoPtr_verb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "verb");
			ProcessStartInfo.NativeFieldInfoPtr_windowStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "windowStyle");
			ProcessStartInfo.NativeFieldInfoPtr_errorDialog = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "errorDialog");
			ProcessStartInfo.NativeFieldInfoPtr_errorDialogParentHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "errorDialogParentHandle");
			ProcessStartInfo.NativeFieldInfoPtr_useShellExecute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "useShellExecute");
			ProcessStartInfo.NativeFieldInfoPtr_userName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "userName");
			ProcessStartInfo.NativeFieldInfoPtr_domain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "domain");
			ProcessStartInfo.NativeFieldInfoPtr_password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "password");
			ProcessStartInfo.NativeFieldInfoPtr_passwordInClearText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "passwordInClearText");
			ProcessStartInfo.NativeFieldInfoPtr_loadUserProfile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "loadUserProfile");
			ProcessStartInfo.NativeFieldInfoPtr_redirectStandardInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "redirectStandardInput");
			ProcessStartInfo.NativeFieldInfoPtr_redirectStandardOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "redirectStandardOutput");
			ProcessStartInfo.NativeFieldInfoPtr_redirectStandardError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "redirectStandardError");
			ProcessStartInfo.NativeFieldInfoPtr_standardOutputEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "standardOutputEncoding");
			ProcessStartInfo.NativeFieldInfoPtr_standardErrorEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "standardErrorEncoding");
			ProcessStartInfo.NativeFieldInfoPtr_createNoWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "createNoWindow");
			ProcessStartInfo.NativeFieldInfoPtr_weakParentProcess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "weakParentProcess");
			ProcessStartInfo.NativeFieldInfoPtr_environmentVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "environmentVariables");
			ProcessStartInfo.NativeFieldInfoPtr_empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "empty");
			ProcessStartInfo.NativeFieldInfoPtr__argumentList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "_argumentList");
			ProcessStartInfo.NativeFieldInfoPtr_environment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "environment");
			ProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, "<StandardInputEncoding>k__BackingField");
			ProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665422);
			ProcessStartInfo.NativeMethodInfoPtr__ctor_Internal_Void_Process_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665423);
			ProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665424);
			ProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665425);
			ProcessStartInfo.NativeMethodInfoPtr_get_ArgumentList_Public_get_Collection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665426);
			ProcessStartInfo.NativeMethodInfoPtr_get_Verb_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665427);
			ProcessStartInfo.NativeMethodInfoPtr_set_Verb_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665428);
			ProcessStartInfo.NativeMethodInfoPtr_get_Arguments_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665429);
			ProcessStartInfo.NativeMethodInfoPtr_set_Arguments_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665430);
			ProcessStartInfo.NativeMethodInfoPtr_get_CreateNoWindow_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665431);
			ProcessStartInfo.NativeMethodInfoPtr_set_CreateNoWindow_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665432);
			ProcessStartInfo.NativeMethodInfoPtr_get_EnvironmentVariables_Public_get_StringDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665433);
			ProcessStartInfo.NativeMethodInfoPtr_get_Environment_Public_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665434);
			ProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardInput_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665435);
			ProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardInput_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665436);
			ProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardOutput_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665437);
			ProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardOutput_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665438);
			ProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardError_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665439);
			ProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardError_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665440);
			ProcessStartInfo.NativeMethodInfoPtr_get_StandardErrorEncoding_Public_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665441);
			ProcessStartInfo.NativeMethodInfoPtr_set_StandardErrorEncoding_Public_set_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665442);
			ProcessStartInfo.NativeMethodInfoPtr_get_StandardOutputEncoding_Public_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665443);
			ProcessStartInfo.NativeMethodInfoPtr_set_StandardOutputEncoding_Public_set_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665444);
			ProcessStartInfo.NativeMethodInfoPtr_get_UseShellExecute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665445);
			ProcessStartInfo.NativeMethodInfoPtr_set_UseShellExecute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665446);
			ProcessStartInfo.NativeMethodInfoPtr_get_UserName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665447);
			ProcessStartInfo.NativeMethodInfoPtr_set_UserName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665448);
			ProcessStartInfo.NativeMethodInfoPtr_get_Password_Public_get_SecureString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665449);
			ProcessStartInfo.NativeMethodInfoPtr_set_Password_Public_set_Void_SecureString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665450);
			ProcessStartInfo.NativeMethodInfoPtr_get_PasswordInClearText_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665451);
			ProcessStartInfo.NativeMethodInfoPtr_set_PasswordInClearText_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665452);
			ProcessStartInfo.NativeMethodInfoPtr_get_Domain_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665453);
			ProcessStartInfo.NativeMethodInfoPtr_set_Domain_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665454);
			ProcessStartInfo.NativeMethodInfoPtr_get_LoadUserProfile_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665455);
			ProcessStartInfo.NativeMethodInfoPtr_set_LoadUserProfile_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665456);
			ProcessStartInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665457);
			ProcessStartInfo.NativeMethodInfoPtr_set_FileName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665458);
			ProcessStartInfo.NativeMethodInfoPtr_get_WorkingDirectory_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665459);
			ProcessStartInfo.NativeMethodInfoPtr_set_WorkingDirectory_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665460);
			ProcessStartInfo.NativeMethodInfoPtr_get_ErrorDialog_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665461);
			ProcessStartInfo.NativeMethodInfoPtr_set_ErrorDialog_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665462);
			ProcessStartInfo.NativeMethodInfoPtr_get_ErrorDialogParentHandle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665463);
			ProcessStartInfo.NativeMethodInfoPtr_set_ErrorDialogParentHandle_Public_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665464);
			ProcessStartInfo.NativeMethodInfoPtr_get_WindowStyle_Public_get_ProcessWindowStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665465);
			ProcessStartInfo.NativeMethodInfoPtr_set_WindowStyle_Public_set_Void_ProcessWindowStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665466);
			ProcessStartInfo.NativeMethodInfoPtr_get_HaveEnvVars_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665467);
			ProcessStartInfo.NativeMethodInfoPtr_get_StandardInputEncoding_Public_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665468);
			ProcessStartInfo.NativeMethodInfoPtr_set_StandardInputEncoding_Public_set_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665469);
			ProcessStartInfo.NativeMethodInfoPtr_get_Verbs_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessStartInfo>.NativeClassPtr, 100665470);
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0000257C File Offset: 0x0000077C
		public ProcessStartInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0005865C File Offset: 0x0005685C
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x00058685 File Offset: 0x00056885
		public unsafe string fileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_fileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x000586AC File Offset: 0x000568AC
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x000586D5 File Offset: 0x000568D5
		public unsafe string arguments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_arguments);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_arguments), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x000586FC File Offset: 0x000568FC
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x00058725 File Offset: 0x00056925
		public unsafe string directory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_directory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_directory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0005874C File Offset: 0x0005694C
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x00058775 File Offset: 0x00056975
		public unsafe string verb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_verb);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_verb), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0005879C File Offset: 0x0005699C
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x000587C4 File Offset: 0x000569C4
		public unsafe ProcessWindowStyle windowStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_windowStyle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_windowStyle)) = value;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x000587E8 File Offset: 0x000569E8
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x00058810 File Offset: 0x00056A10
		public unsafe bool errorDialog
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_errorDialog);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_errorDialog)) = value;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x00058834 File Offset: 0x00056A34
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x0005885C File Offset: 0x00056A5C
		public unsafe IntPtr errorDialogParentHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_errorDialogParentHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_errorDialogParentHandle)) = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x00058880 File Offset: 0x00056A80
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x000588A8 File Offset: 0x00056AA8
		public unsafe bool useShellExecute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_useShellExecute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_useShellExecute)) = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x000588CC File Offset: 0x00056ACC
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x000588F5 File Offset: 0x00056AF5
		public unsafe string userName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_userName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_userName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0005891C File Offset: 0x00056B1C
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x00058945 File Offset: 0x00056B45
		public unsafe string domain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_domain);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_domain), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x0005896C File Offset: 0x00056B6C
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x000589A0 File Offset: 0x00056BA0
		public unsafe SecureString password
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_password);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecureString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_password), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x000589C8 File Offset: 0x00056BC8
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x000589F1 File Offset: 0x00056BF1
		public unsafe string passwordInClearText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_passwordInClearText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_passwordInClearText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x00058A18 File Offset: 0x00056C18
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x00058A40 File Offset: 0x00056C40
		public unsafe bool loadUserProfile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_loadUserProfile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_loadUserProfile)) = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x00058A64 File Offset: 0x00056C64
		// (set) Token: 0x06001119 RID: 4377 RVA: 0x00058A8C File Offset: 0x00056C8C
		public unsafe bool redirectStandardInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_redirectStandardInput);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_redirectStandardInput)) = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x00058AB0 File Offset: 0x00056CB0
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x00058AD8 File Offset: 0x00056CD8
		public unsafe bool redirectStandardOutput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_redirectStandardOutput);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_redirectStandardOutput)) = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x00058AFC File Offset: 0x00056CFC
		// (set) Token: 0x0600111D RID: 4381 RVA: 0x00058B24 File Offset: 0x00056D24
		public unsafe bool redirectStandardError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_redirectStandardError);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_redirectStandardError)) = value;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x00058B48 File Offset: 0x00056D48
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x00058B7C File Offset: 0x00056D7C
		public unsafe Encoding standardOutputEncoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_standardOutputEncoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_standardOutputEncoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x00058BA4 File Offset: 0x00056DA4
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x00058BD8 File Offset: 0x00056DD8
		public unsafe Encoding standardErrorEncoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_standardErrorEncoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_standardErrorEncoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x00058C00 File Offset: 0x00056E00
		// (set) Token: 0x06001123 RID: 4387 RVA: 0x00058C28 File Offset: 0x00056E28
		public unsafe bool createNoWindow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_createNoWindow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_createNoWindow)) = value;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x00058C4C File Offset: 0x00056E4C
		// (set) Token: 0x06001125 RID: 4389 RVA: 0x00058C80 File Offset: 0x00056E80
		public unsafe WeakReference weakParentProcess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_weakParentProcess);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_weakParentProcess), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x00058CA8 File Offset: 0x00056EA8
		// (set) Token: 0x06001127 RID: 4391 RVA: 0x00058CDC File Offset: 0x00056EDC
		public unsafe StringDictionary environmentVariables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_environmentVariables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_environmentVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x00058D04 File Offset: 0x00056F04
		// (set) Token: 0x06001129 RID: 4393 RVA: 0x00058D2F File Offset: 0x00056F2F
		public unsafe static Il2CppStringArray empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ProcessStartInfo.NativeFieldInfoPtr_empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProcessStartInfo.NativeFieldInfoPtr_empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x00058D44 File Offset: 0x00056F44
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x00058D78 File Offset: 0x00056F78
		public unsafe Collection<string> _argumentList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr__argumentList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr__argumentList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x00058DA0 File Offset: 0x00056FA0
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x00058DD4 File Offset: 0x00056FD4
		public unsafe IDictionary<string, string> environment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_environment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_environment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x00058DFC File Offset: 0x00056FFC
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x00058E30 File Offset: 0x00057030
		public unsafe Encoding field_Private_Encoding_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D2C RID: 3372
		private static readonly IntPtr NativeFieldInfoPtr_fileName;

		// Token: 0x04000D2D RID: 3373
		private static readonly IntPtr NativeFieldInfoPtr_arguments;

		// Token: 0x04000D2E RID: 3374
		private static readonly IntPtr NativeFieldInfoPtr_directory;

		// Token: 0x04000D2F RID: 3375
		private static readonly IntPtr NativeFieldInfoPtr_verb;

		// Token: 0x04000D30 RID: 3376
		private static readonly IntPtr NativeFieldInfoPtr_windowStyle;

		// Token: 0x04000D31 RID: 3377
		private static readonly IntPtr NativeFieldInfoPtr_errorDialog;

		// Token: 0x04000D32 RID: 3378
		private static readonly IntPtr NativeFieldInfoPtr_errorDialogParentHandle;

		// Token: 0x04000D33 RID: 3379
		private static readonly IntPtr NativeFieldInfoPtr_useShellExecute;

		// Token: 0x04000D34 RID: 3380
		private static readonly IntPtr NativeFieldInfoPtr_userName;

		// Token: 0x04000D35 RID: 3381
		private static readonly IntPtr NativeFieldInfoPtr_domain;

		// Token: 0x04000D36 RID: 3382
		private static readonly IntPtr NativeFieldInfoPtr_password;

		// Token: 0x04000D37 RID: 3383
		private static readonly IntPtr NativeFieldInfoPtr_passwordInClearText;

		// Token: 0x04000D38 RID: 3384
		private static readonly IntPtr NativeFieldInfoPtr_loadUserProfile;

		// Token: 0x04000D39 RID: 3385
		private static readonly IntPtr NativeFieldInfoPtr_redirectStandardInput;

		// Token: 0x04000D3A RID: 3386
		private static readonly IntPtr NativeFieldInfoPtr_redirectStandardOutput;

		// Token: 0x04000D3B RID: 3387
		private static readonly IntPtr NativeFieldInfoPtr_redirectStandardError;

		// Token: 0x04000D3C RID: 3388
		private static readonly IntPtr NativeFieldInfoPtr_standardOutputEncoding;

		// Token: 0x04000D3D RID: 3389
		private static readonly IntPtr NativeFieldInfoPtr_standardErrorEncoding;

		// Token: 0x04000D3E RID: 3390
		private static readonly IntPtr NativeFieldInfoPtr_createNoWindow;

		// Token: 0x04000D3F RID: 3391
		private static readonly IntPtr NativeFieldInfoPtr_weakParentProcess;

		// Token: 0x04000D40 RID: 3392
		private static readonly IntPtr NativeFieldInfoPtr_environmentVariables;

		// Token: 0x04000D41 RID: 3393
		private static readonly IntPtr NativeFieldInfoPtr_empty;

		// Token: 0x04000D42 RID: 3394
		private static readonly IntPtr NativeFieldInfoPtr__argumentList;

		// Token: 0x04000D43 RID: 3395
		private static readonly IntPtr NativeFieldInfoPtr_environment;

		// Token: 0x04000D44 RID: 3396
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Encoding_0;

		// Token: 0x04000D45 RID: 3397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D46 RID: 3398
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Process_0;

		// Token: 0x04000D47 RID: 3399
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000D48 RID: 3400
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04000D49 RID: 3401
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentList_Public_get_Collection_1_String_0;

		// Token: 0x04000D4A RID: 3402
		private static readonly IntPtr NativeMethodInfoPtr_get_Verb_Public_get_String_0;

		// Token: 0x04000D4B RID: 3403
		private static readonly IntPtr NativeMethodInfoPtr_set_Verb_Public_set_Void_String_0;

		// Token: 0x04000D4C RID: 3404
		private static readonly IntPtr NativeMethodInfoPtr_get_Arguments_Public_get_String_0;

		// Token: 0x04000D4D RID: 3405
		private static readonly IntPtr NativeMethodInfoPtr_set_Arguments_Public_set_Void_String_0;

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeMethodInfoPtr_get_CreateNoWindow_Public_get_Boolean_0;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeMethodInfoPtr_set_CreateNoWindow_Public_set_Void_Boolean_0;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeMethodInfoPtr_get_EnvironmentVariables_Public_get_StringDictionary_0;

		// Token: 0x04000D51 RID: 3409
		private static readonly IntPtr NativeMethodInfoPtr_get_Environment_Public_get_IDictionary_2_String_String_0;

		// Token: 0x04000D52 RID: 3410
		private static readonly IntPtr NativeMethodInfoPtr_get_RedirectStandardInput_Public_get_Boolean_0;

		// Token: 0x04000D53 RID: 3411
		private static readonly IntPtr NativeMethodInfoPtr_set_RedirectStandardInput_Public_set_Void_Boolean_0;

		// Token: 0x04000D54 RID: 3412
		private static readonly IntPtr NativeMethodInfoPtr_get_RedirectStandardOutput_Public_get_Boolean_0;

		// Token: 0x04000D55 RID: 3413
		private static readonly IntPtr NativeMethodInfoPtr_set_RedirectStandardOutput_Public_set_Void_Boolean_0;

		// Token: 0x04000D56 RID: 3414
		private static readonly IntPtr NativeMethodInfoPtr_get_RedirectStandardError_Public_get_Boolean_0;

		// Token: 0x04000D57 RID: 3415
		private static readonly IntPtr NativeMethodInfoPtr_set_RedirectStandardError_Public_set_Void_Boolean_0;

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardErrorEncoding_Public_get_Encoding_0;

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeMethodInfoPtr_set_StandardErrorEncoding_Public_set_Void_Encoding_0;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardOutputEncoding_Public_get_Encoding_0;

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeMethodInfoPtr_set_StandardOutputEncoding_Public_set_Void_Encoding_0;

		// Token: 0x04000D5C RID: 3420
		private static readonly IntPtr NativeMethodInfoPtr_get_UseShellExecute_Public_get_Boolean_0;

		// Token: 0x04000D5D RID: 3421
		private static readonly IntPtr NativeMethodInfoPtr_set_UseShellExecute_Public_set_Void_Boolean_0;

		// Token: 0x04000D5E RID: 3422
		private static readonly IntPtr NativeMethodInfoPtr_get_UserName_Public_get_String_0;

		// Token: 0x04000D5F RID: 3423
		private static readonly IntPtr NativeMethodInfoPtr_set_UserName_Public_set_Void_String_0;

		// Token: 0x04000D60 RID: 3424
		private static readonly IntPtr NativeMethodInfoPtr_get_Password_Public_get_SecureString_0;

		// Token: 0x04000D61 RID: 3425
		private static readonly IntPtr NativeMethodInfoPtr_set_Password_Public_set_Void_SecureString_0;

		// Token: 0x04000D62 RID: 3426
		private static readonly IntPtr NativeMethodInfoPtr_get_PasswordInClearText_Public_get_String_0;

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeMethodInfoPtr_set_PasswordInClearText_Public_set_Void_String_0;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeMethodInfoPtr_get_Domain_Public_get_String_0;

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeMethodInfoPtr_set_Domain_Public_set_Void_String_0;

		// Token: 0x04000D66 RID: 3430
		private static readonly IntPtr NativeMethodInfoPtr_get_LoadUserProfile_Public_get_Boolean_0;

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeMethodInfoPtr_set_LoadUserProfile_Public_set_Void_Boolean_0;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeMethodInfoPtr_get_FileName_Public_get_String_0;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeMethodInfoPtr_set_FileName_Public_set_Void_String_0;

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeMethodInfoPtr_get_WorkingDirectory_Public_get_String_0;

		// Token: 0x04000D6B RID: 3435
		private static readonly IntPtr NativeMethodInfoPtr_set_WorkingDirectory_Public_set_Void_String_0;

		// Token: 0x04000D6C RID: 3436
		private static readonly IntPtr NativeMethodInfoPtr_get_ErrorDialog_Public_get_Boolean_0;

		// Token: 0x04000D6D RID: 3437
		private static readonly IntPtr NativeMethodInfoPtr_set_ErrorDialog_Public_set_Void_Boolean_0;

		// Token: 0x04000D6E RID: 3438
		private static readonly IntPtr NativeMethodInfoPtr_get_ErrorDialogParentHandle_Public_get_IntPtr_0;

		// Token: 0x04000D6F RID: 3439
		private static readonly IntPtr NativeMethodInfoPtr_set_ErrorDialogParentHandle_Public_set_Void_IntPtr_0;

		// Token: 0x04000D70 RID: 3440
		private static readonly IntPtr NativeMethodInfoPtr_get_WindowStyle_Public_get_ProcessWindowStyle_0;

		// Token: 0x04000D71 RID: 3441
		private static readonly IntPtr NativeMethodInfoPtr_set_WindowStyle_Public_set_Void_ProcessWindowStyle_0;

		// Token: 0x04000D72 RID: 3442
		private static readonly IntPtr NativeMethodInfoPtr_get_HaveEnvVars_Internal_get_Boolean_0;

		// Token: 0x04000D73 RID: 3443
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardInputEncoding_Public_get_Encoding_0;

		// Token: 0x04000D74 RID: 3444
		private static readonly IntPtr NativeMethodInfoPtr_set_StandardInputEncoding_Public_set_Void_Encoding_0;

		// Token: 0x04000D75 RID: 3445
		private static readonly IntPtr NativeMethodInfoPtr_get_Verbs_Public_get_Il2CppStringArray_0;
	}
}
