using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace Crosstales.Common.Util
{
	// Token: 0x02000081 RID: 129
	public class CTProcessStartInfo : Object
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x00026D10 File Offset: 0x00024F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036445, XrefRangeEnd = 1036449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CTProcessStartInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00026D5C File Offset: 0x00024F5C
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x00026DAC File Offset: 0x00024FAC
		public unsafe bool UseThread
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_UseThread_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_UseThread_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00026E00 File Offset: 0x00025000
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x00026E50 File Offset: 0x00025050
		public unsafe bool UseCmdExecute
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_UseCmdExecute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_UseCmdExecute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00026EA4 File Offset: 0x000250A4
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x00026EF0 File Offset: 0x000250F0
		public unsafe string FileName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_FileName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x00026F4C File Offset: 0x0002514C
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x00026F98 File Offset: 0x00025198
		public unsafe string Arguments
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_Arguments_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_Arguments_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x00026FF4 File Offset: 0x000251F4
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x00027044 File Offset: 0x00025244
		public unsafe bool CreateNoWindow
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_CreateNoWindow_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_CreateNoWindow_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00027098 File Offset: 0x00025298
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x000270E4 File Offset: 0x000252E4
		public unsafe string WorkingDirectory
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_WorkingDirectory_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_WorkingDirectory_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x00027140 File Offset: 0x00025340
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x00027190 File Offset: 0x00025390
		public unsafe bool RedirectStandardOutput
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardOutput_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardOutput_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x000271E4 File Offset: 0x000253E4
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00027234 File Offset: 0x00025434
		public unsafe bool RedirectStandardError
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardError_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardError_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00027288 File Offset: 0x00025488
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x000272E0 File Offset: 0x000254E0
		public unsafe Encoding StandardOutputEncoding
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_StandardOutputEncoding_Public_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_StandardOutputEncoding_Public_set_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0002733C File Offset: 0x0002553C
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x00027394 File Offset: 0x00025594
		public unsafe Encoding StandardErrorEncoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_StandardErrorEncoding_Public_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_StandardErrorEncoding_Public_set_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x000273F0 File Offset: 0x000255F0
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x00027440 File Offset: 0x00025640
		public unsafe bool UseShellExecute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_get_UseShellExecute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcessStartInfo.NativeMethodInfoPtr_set_UseShellExecute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00027494 File Offset: 0x00025694
		// Note: this type is marked as 'beforefieldinit'.
		static CTProcessStartInfo()
		{
			Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "CTProcessStartInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr);
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<UseThread>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<UseCmdExecute>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<FileName>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<Arguments>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<CreateNoWindow>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<WorkingDirectory>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<RedirectStandardOutput>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<RedirectStandardError>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<StandardOutputEncoding>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<StandardErrorEncoding>k__BackingField");
			CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, "<UseShellExecute>k__BackingField");
			CTProcessStartInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664155);
			CTProcessStartInfo.NativeMethodInfoPtr_get_UseThread_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664156);
			CTProcessStartInfo.NativeMethodInfoPtr_set_UseThread_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664157);
			CTProcessStartInfo.NativeMethodInfoPtr_get_UseCmdExecute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664158);
			CTProcessStartInfo.NativeMethodInfoPtr_set_UseCmdExecute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664159);
			CTProcessStartInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664160);
			CTProcessStartInfo.NativeMethodInfoPtr_set_FileName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664161);
			CTProcessStartInfo.NativeMethodInfoPtr_get_Arguments_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664162);
			CTProcessStartInfo.NativeMethodInfoPtr_set_Arguments_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664163);
			CTProcessStartInfo.NativeMethodInfoPtr_get_CreateNoWindow_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664164);
			CTProcessStartInfo.NativeMethodInfoPtr_set_CreateNoWindow_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664165);
			CTProcessStartInfo.NativeMethodInfoPtr_get_WorkingDirectory_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664166);
			CTProcessStartInfo.NativeMethodInfoPtr_set_WorkingDirectory_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664167);
			CTProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardOutput_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664168);
			CTProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardOutput_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664169);
			CTProcessStartInfo.NativeMethodInfoPtr_get_RedirectStandardError_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664170);
			CTProcessStartInfo.NativeMethodInfoPtr_set_RedirectStandardError_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664171);
			CTProcessStartInfo.NativeMethodInfoPtr_get_StandardOutputEncoding_Public_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664172);
			CTProcessStartInfo.NativeMethodInfoPtr_set_StandardOutputEncoding_Public_set_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664173);
			CTProcessStartInfo.NativeMethodInfoPtr_get_StandardErrorEncoding_Public_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664174);
			CTProcessStartInfo.NativeMethodInfoPtr_set_StandardErrorEncoding_Public_set_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664175);
			CTProcessStartInfo.NativeMethodInfoPtr_get_UseShellExecute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664176);
			CTProcessStartInfo.NativeMethodInfoPtr_set_UseShellExecute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcessStartInfo>.NativeClassPtr, 100664177);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x000027A0 File Offset: 0x000009A0
		public CTProcessStartInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0002776C File Offset: 0x0002596C
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00027794 File Offset: 0x00025994
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x000277B8 File Offset: 0x000259B8
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x000277E0 File Offset: 0x000259E0
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x00027804 File Offset: 0x00025A04
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x0002782D File Offset: 0x00025A2D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x00027854 File Offset: 0x00025A54
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x0002787D File Offset: 0x00025A7D
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x000278A4 File Offset: 0x00025AA4
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x000278CC File Offset: 0x00025ACC
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x000278F0 File Offset: 0x00025AF0
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x00027919 File Offset: 0x00025B19
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00027940 File Offset: 0x00025B40
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x00027968 File Offset: 0x00025B68
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0002798C File Offset: 0x00025B8C
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x000279B4 File Offset: 0x00025BB4
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x000279D8 File Offset: 0x00025BD8
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00027A0C File Offset: 0x00025C0C
		public unsafe Encoding field_Private_Encoding_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00027A34 File Offset: 0x00025C34
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00027A68 File Offset: 0x00025C68
		public unsafe Encoding field_Private_Encoding_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Encoding_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00027A90 File Offset: 0x00025C90
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x00027AB8 File Offset: 0x00025CB8
		public unsafe bool field_Private_Boolean_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcessStartInfo.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
			}
		}

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Encoding_0;

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Encoding_1;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_get_UseThread_Public_get_Boolean_0;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeMethodInfoPtr_set_UseThread_Public_set_Void_Boolean_0;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeMethodInfoPtr_get_UseCmdExecute_Public_get_Boolean_0;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeMethodInfoPtr_set_UseCmdExecute_Public_set_Void_Boolean_0;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeMethodInfoPtr_get_FileName_Public_get_String_0;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeMethodInfoPtr_set_FileName_Public_set_Void_String_0;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeMethodInfoPtr_get_Arguments_Public_get_String_0;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeMethodInfoPtr_set_Arguments_Public_set_Void_String_0;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeMethodInfoPtr_get_CreateNoWindow_Public_get_Boolean_0;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_set_CreateNoWindow_Public_set_Void_Boolean_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_get_WorkingDirectory_Public_get_String_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr_set_WorkingDirectory_Public_set_Void_String_0;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeMethodInfoPtr_get_RedirectStandardOutput_Public_get_Boolean_0;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeMethodInfoPtr_set_RedirectStandardOutput_Public_set_Void_Boolean_0;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr_get_RedirectStandardError_Public_get_Boolean_0;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeMethodInfoPtr_set_RedirectStandardError_Public_set_Void_Boolean_0;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardOutputEncoding_Public_get_Encoding_0;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeMethodInfoPtr_set_StandardOutputEncoding_Public_set_Void_Encoding_0;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardErrorEncoding_Public_get_Encoding_0;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeMethodInfoPtr_set_StandardErrorEncoding_Public_set_Void_Encoding_0;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeMethodInfoPtr_get_UseShellExecute_Public_get_Boolean_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeMethodInfoPtr_set_UseShellExecute_Public_set_Void_Boolean_0;
	}
}
