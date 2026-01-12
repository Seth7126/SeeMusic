using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;

namespace Crosstales.Common.Util
{
	// Token: 0x0200007B RID: 123
	public class CTProcess : Object
	{
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x00024A24 File Offset: 0x00022C24
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x00024A74 File Offset: 0x00022C74
		public unsafe IntPtr Handle
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 172953, RefRangeEnd = 172954, XrefRangeStart = 172953, XrefRangeEnd = 172954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_Handle_Private_set_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00024AC8 File Offset: 0x00022CC8
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x00024B18 File Offset: 0x00022D18
		public unsafe int Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_Id_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_Id_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00024B6C File Offset: 0x00022D6C
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x00024BC4 File Offset: 0x00022DC4
		public unsafe CTProcessStartInfo StartInfo
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_StartInfo_Public_get_CTProcessStartInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CTProcessStartInfo>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036000, XrefRangeEnd = 1036001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_StartInfo_Public_set_Void_CTProcessStartInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00024C20 File Offset: 0x00022E20
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x00024C70 File Offset: 0x00022E70
		public unsafe bool HasExited
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_HasExited_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_HasExited_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x00024CC4 File Offset: 0x00022EC4
		public unsafe uint ExitCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_ExitCode_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00024D14 File Offset: 0x00022F14
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x00024D64 File Offset: 0x00022F64
		public unsafe DateTime StartTime
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_StartTime_Private_set_Void_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00024DB8 File Offset: 0x00022FB8
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x00024E08 File Offset: 0x00023008
		public unsafe DateTime ExitTime
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_ExitTime_Private_set_Void_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00024E5C File Offset: 0x0002305C
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x00024EB4 File Offset: 0x000230B4
		public unsafe StreamReader StandardOutput
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_StandardOutput_Public_get_StreamReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_StandardOutput_Private_set_Void_StreamReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x00024F10 File Offset: 0x00023110
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x00024F68 File Offset: 0x00023168
		public unsafe StreamReader StandardError
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_StandardError_Public_get_StreamReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_StandardError_Private_set_Void_StreamReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x00024FC4 File Offset: 0x000231C4
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x00025014 File Offset: 0x00023214
		public unsafe bool isBusy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_get_isBusy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_set_isBusy_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00025068 File Offset: 0x00023268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036001, XrefRangeEnd = 1036005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Exited(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_add_Exited_Public_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000250C4 File Offset: 0x000232C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036005, XrefRangeEnd = 1036009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Exited(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_remove_Exited_Public_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00025120 File Offset: 0x00023320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036009, XrefRangeEnd = 1036013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OutputDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_add_OutputDataReceived_Public_add_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x0002517C File Offset: 0x0002337C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036013, XrefRangeEnd = 1036017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OutputDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_remove_OutputDataReceived_Public_rem_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000251D8 File Offset: 0x000233D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036017, XrefRangeEnd = 1036021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ErrorDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_add_ErrorDataReceived_Public_add_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00025234 File Offset: 0x00023434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036021, XrefRangeEnd = 1036025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ErrorDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_remove_ErrorDataReceived_Public_rem_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00025290 File Offset: 0x00023490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036025, XrefRangeEnd = 1036043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onExited()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_onExited_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000252D4 File Offset: 0x000234D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1036065, RefRangeEnd = 1036068, XrefRangeStart = 1036043, XrefRangeEnd = 1036065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00025318 File Offset: 0x00023518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036068, XrefRangeEnd = 1036070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start(CTProcessStartInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_Start_Public_Void_CTProcessStartInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00025374 File Offset: 0x00023574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036070, XrefRangeEnd = 1036077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Kill()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_Kill_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x000253B8 File Offset: 0x000235B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036077, XrefRangeEnd = 1036089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitForExit(int milliseconds = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref milliseconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_WaitForExit_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0002540C File Offset: 0x0002360C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036089, XrefRangeEnd = 1036101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginOutputReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_BeginOutputReadLine_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00025450 File Offset: 0x00023650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036101, XrefRangeEnd = 1036113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginErrorReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_BeginErrorReadLine_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00025494 File Offset: 0x00023694
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1036134, RefRangeEnd = 1036140, XrefRangeStart = 1036113, XrefRangeEnd = 1036134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000254D8 File Offset: 0x000236D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1036327, RefRangeEnd = 1036328, XrefRangeStart = 1036140, XrefRangeEnd = 1036327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void createProcess()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_createProcess_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0002551C File Offset: 0x0002371C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036328, XrefRangeEnd = 1036336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_cleanup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00025560 File Offset: 0x00023760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036336, XrefRangeEnd = 1036359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void watchStdOut()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_watchStdOut_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x000255A4 File Offset: 0x000237A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036359, XrefRangeEnd = 1036382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void watchStdErr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_watchStdErr_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x000255E8 File Offset: 0x000237E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1036406, RefRangeEnd = 1036408, XrefRangeStart = 1036382, XrefRangeEnd = 1036406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DataReceivedEventArgs createMockDataReceivedEventArgs(string data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr_createMockDataReceivedEventArgs_Private_Static_DataReceivedEventArgs_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataReceivedEventArgs>(intPtr3) : null;
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00025648 File Offset: 0x00023848
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1036420, RefRangeEnd = 1036422, XrefRangeStart = 1036408, XrefRangeEnd = 1036420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CTProcess()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CTProcess>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTProcess.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00025694 File Offset: 0x00023894
		// Note: this type is marked as 'beforefieldinit'.
		static CTProcess()
		{
			Il2CppClassPointerStore<CTProcess>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "CTProcess");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CTProcess>.NativeClassPtr);
			CTProcess.NativeFieldInfoPtr_exitCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "exitCode");
			CTProcess.NativeFieldInfoPtr_startInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "startInfo");
			CTProcess.NativeFieldInfoPtr_field_Private_IntPtr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<Handle>k__BackingField");
			CTProcess.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<Id>k__BackingField");
			CTProcess.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<HasExited>k__BackingField");
			CTProcess.NativeFieldInfoPtr_field_Private_DateTime_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<StartTime>k__BackingField");
			CTProcess.NativeFieldInfoPtr_field_Private_DateTime_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<ExitTime>k__BackingField");
			CTProcess.NativeFieldInfoPtr_field_Private_StreamReader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<StandardOutput>k__BackingField");
			CTProcess.NativeFieldInfoPtr_field_Private_StreamReader_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<StandardError>k__BackingField");
			CTProcess.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "<isBusy>k__BackingField");
			CTProcess.NativeFieldInfoPtr_Exited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "Exited");
			CTProcess.NativeFieldInfoPtr_OutputDataReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "OutputDataReceived");
			CTProcess.NativeFieldInfoPtr_ErrorDataReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "ErrorDataReceived");
			CTProcess.NativeFieldInfoPtr_threadHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "threadHandle");
			CTProcess.NativeFieldInfoPtr_eventFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "eventFields");
			CTProcess.NativeFieldInfoPtr_Infinite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "Infinite");
			CTProcess.NativeFieldInfoPtr_CREATE_NO_WINDOW = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, "CREATE_NO_WINDOW");
			CTProcess.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664109);
			CTProcess.NativeMethodInfoPtr_set_Handle_Private_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664110);
			CTProcess.NativeMethodInfoPtr_get_Id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664111);
			CTProcess.NativeMethodInfoPtr_set_Id_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664112);
			CTProcess.NativeMethodInfoPtr_get_StartInfo_Public_get_CTProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664113);
			CTProcess.NativeMethodInfoPtr_set_StartInfo_Public_set_Void_CTProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664114);
			CTProcess.NativeMethodInfoPtr_get_HasExited_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664115);
			CTProcess.NativeMethodInfoPtr_set_HasExited_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664116);
			CTProcess.NativeMethodInfoPtr_get_ExitCode_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664117);
			CTProcess.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664118);
			CTProcess.NativeMethodInfoPtr_set_StartTime_Private_set_Void_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664119);
			CTProcess.NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664120);
			CTProcess.NativeMethodInfoPtr_set_ExitTime_Private_set_Void_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664121);
			CTProcess.NativeMethodInfoPtr_get_StandardOutput_Public_get_StreamReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664122);
			CTProcess.NativeMethodInfoPtr_set_StandardOutput_Private_set_Void_StreamReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664123);
			CTProcess.NativeMethodInfoPtr_get_StandardError_Public_get_StreamReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664124);
			CTProcess.NativeMethodInfoPtr_set_StandardError_Private_set_Void_StreamReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664125);
			CTProcess.NativeMethodInfoPtr_get_isBusy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664126);
			CTProcess.NativeMethodInfoPtr_set_isBusy_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664127);
			CTProcess.NativeMethodInfoPtr_add_Exited_Public_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664128);
			CTProcess.NativeMethodInfoPtr_remove_Exited_Public_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664129);
			CTProcess.NativeMethodInfoPtr_add_OutputDataReceived_Public_add_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664130);
			CTProcess.NativeMethodInfoPtr_remove_OutputDataReceived_Public_rem_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664131);
			CTProcess.NativeMethodInfoPtr_add_ErrorDataReceived_Public_add_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664132);
			CTProcess.NativeMethodInfoPtr_remove_ErrorDataReceived_Public_rem_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664133);
			CTProcess.NativeMethodInfoPtr_onExited_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664134);
			CTProcess.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664135);
			CTProcess.NativeMethodInfoPtr_Start_Public_Void_CTProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664136);
			CTProcess.NativeMethodInfoPtr_Kill_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664137);
			CTProcess.NativeMethodInfoPtr_WaitForExit_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664138);
			CTProcess.NativeMethodInfoPtr_BeginOutputReadLine_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664139);
			CTProcess.NativeMethodInfoPtr_BeginErrorReadLine_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664140);
			CTProcess.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664141);
			CTProcess.NativeMethodInfoPtr_createProcess_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664142);
			CTProcess.NativeMethodInfoPtr_cleanup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664143);
			CTProcess.NativeMethodInfoPtr_watchStdOut_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664144);
			CTProcess.NativeMethodInfoPtr_watchStdErr_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664145);
			CTProcess.NativeMethodInfoPtr_createMockDataReceivedEventArgs_Private_Static_DataReceivedEventArgs_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664146);
			CTProcess.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTProcess>.NativeClassPtr, 100664147);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x000027A0 File Offset: 0x000009A0
		public CTProcess(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00025B24 File Offset: 0x00023D24
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x00025B4C File Offset: 0x00023D4C
		public unsafe uint exitCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_exitCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_exitCode)) = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00025B70 File Offset: 0x00023D70
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x00025BA4 File Offset: 0x00023DA4
		public unsafe CTProcessStartInfo startInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_startInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CTProcessStartInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_startInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00025BCC File Offset: 0x00023DCC
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00025BF4 File Offset: 0x00023DF4
		public unsafe IntPtr field_Private_IntPtr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_IntPtr_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_IntPtr_0)) = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00025C18 File Offset: 0x00023E18
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00025C40 File Offset: 0x00023E40
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00025C64 File Offset: 0x00023E64
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00025C8C File Offset: 0x00023E8C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00025CB0 File Offset: 0x00023EB0
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00025CD8 File Offset: 0x00023ED8
		public unsafe DateTime field_Private_DateTime_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_DateTime_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_DateTime_0)) = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00025CFC File Offset: 0x00023EFC
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00025D24 File Offset: 0x00023F24
		public unsafe DateTime field_Private_DateTime_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_DateTime_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_DateTime_1)) = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00025D48 File Offset: 0x00023F48
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00025D7C File Offset: 0x00023F7C
		public unsafe StreamReader field_Private_StreamReader_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_StreamReader_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_StreamReader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00025DA4 File Offset: 0x00023FA4
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x00025DD8 File Offset: 0x00023FD8
		public unsafe StreamReader field_Private_StreamReader_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_StreamReader_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_StreamReader_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00025E00 File Offset: 0x00024000
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x00025E28 File Offset: 0x00024028
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00025E4C File Offset: 0x0002404C
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00025E80 File Offset: 0x00024080
		public unsafe EventHandler Exited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_Exited);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_Exited), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00025EA8 File Offset: 0x000240A8
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x00025EDC File Offset: 0x000240DC
		public unsafe DataReceivedEventHandler OutputDataReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_OutputDataReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataReceivedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_OutputDataReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00025F04 File Offset: 0x00024104
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00025F38 File Offset: 0x00024138
		public unsafe DataReceivedEventHandler ErrorDataReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_ErrorDataReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataReceivedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_ErrorDataReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00025F60 File Offset: 0x00024160
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00025F88 File Offset: 0x00024188
		public unsafe IntPtr threadHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_threadHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTProcess.NativeFieldInfoPtr_threadHandle)) = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00025FAC File Offset: 0x000241AC
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x00025FD7 File Offset: 0x000241D7
		public unsafe static Il2CppReferenceArray<FieldInfo> eventFields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CTProcess.NativeFieldInfoPtr_eventFields, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FieldInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CTProcess.NativeFieldInfoPtr_eventFields, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00025FEC File Offset: 0x000241EC
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x0002600A File Offset: 0x0002420A
		public unsafe static uint Infinite
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CTProcess.NativeFieldInfoPtr_Infinite, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CTProcess.NativeFieldInfoPtr_Infinite, (void*)(&value));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0002601C File Offset: 0x0002421C
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x0002603A File Offset: 0x0002423A
		public unsafe static uint CREATE_NO_WINDOW
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CTProcess.NativeFieldInfoPtr_CREATE_NO_WINDOW, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CTProcess.NativeFieldInfoPtr_CREATE_NO_WINDOW, (void*)(&value));
			}
		}

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeFieldInfoPtr_exitCode;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeFieldInfoPtr_startInfo;

		// Token: 0x04000558 RID: 1368
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IntPtr_0;

		// Token: 0x04000559 RID: 1369
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DateTime_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DateTime_1;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StreamReader_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StreamReader_1;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeFieldInfoPtr_Exited;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeFieldInfoPtr_OutputDataReceived;

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeFieldInfoPtr_ErrorDataReceived;

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeFieldInfoPtr_threadHandle;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeFieldInfoPtr_eventFields;

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeFieldInfoPtr_Infinite;

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeFieldInfoPtr_CREATE_NO_WINDOW;

		// Token: 0x04000567 RID: 1383
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0;

		// Token: 0x04000568 RID: 1384
		private static readonly IntPtr NativeMethodInfoPtr_set_Handle_Private_set_Void_IntPtr_0;

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_Int32_0;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_Int32_0;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeMethodInfoPtr_get_StartInfo_Public_get_CTProcessStartInfo_0;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeMethodInfoPtr_set_StartInfo_Public_set_Void_CTProcessStartInfo_0;

		// Token: 0x0400056D RID: 1389
		private static readonly IntPtr NativeMethodInfoPtr_get_HasExited_Public_get_Boolean_0;

		// Token: 0x0400056E RID: 1390
		private static readonly IntPtr NativeMethodInfoPtr_set_HasExited_Private_set_Void_Boolean_0;

		// Token: 0x0400056F RID: 1391
		private static readonly IntPtr NativeMethodInfoPtr_get_ExitCode_Public_get_UInt32_0;

		// Token: 0x04000570 RID: 1392
		private static readonly IntPtr NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0;

		// Token: 0x04000571 RID: 1393
		private static readonly IntPtr NativeMethodInfoPtr_set_StartTime_Private_set_Void_DateTime_0;

		// Token: 0x04000572 RID: 1394
		private static readonly IntPtr NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0;

		// Token: 0x04000573 RID: 1395
		private static readonly IntPtr NativeMethodInfoPtr_set_ExitTime_Private_set_Void_DateTime_0;

		// Token: 0x04000574 RID: 1396
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardOutput_Public_get_StreamReader_0;

		// Token: 0x04000575 RID: 1397
		private static readonly IntPtr NativeMethodInfoPtr_set_StandardOutput_Private_set_Void_StreamReader_0;

		// Token: 0x04000576 RID: 1398
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardError_Public_get_StreamReader_0;

		// Token: 0x04000577 RID: 1399
		private static readonly IntPtr NativeMethodInfoPtr_set_StandardError_Private_set_Void_StreamReader_0;

		// Token: 0x04000578 RID: 1400
		private static readonly IntPtr NativeMethodInfoPtr_get_isBusy_Public_get_Boolean_0;

		// Token: 0x04000579 RID: 1401
		private static readonly IntPtr NativeMethodInfoPtr_set_isBusy_Private_set_Void_Boolean_0;

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeMethodInfoPtr_add_Exited_Public_add_Void_EventHandler_0;

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeMethodInfoPtr_remove_Exited_Public_rem_Void_EventHandler_0;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr_add_OutputDataReceived_Public_add_Void_DataReceivedEventHandler_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_remove_OutputDataReceived_Public_rem_Void_DataReceivedEventHandler_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr_add_ErrorDataReceived_Public_add_Void_DataReceivedEventHandler_0;

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeMethodInfoPtr_remove_ErrorDataReceived_Public_rem_Void_DataReceivedEventHandler_0;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeMethodInfoPtr_onExited_Private_Void_0;

		// Token: 0x04000581 RID: 1409
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_CTProcessStartInfo_0;

		// Token: 0x04000583 RID: 1411
		private static readonly IntPtr NativeMethodInfoPtr_Kill_Public_Void_0;

		// Token: 0x04000584 RID: 1412
		private static readonly IntPtr NativeMethodInfoPtr_WaitForExit_Public_Void_Int32_0;

		// Token: 0x04000585 RID: 1413
		private static readonly IntPtr NativeMethodInfoPtr_BeginOutputReadLine_Public_Void_0;

		// Token: 0x04000586 RID: 1414
		private static readonly IntPtr NativeMethodInfoPtr_BeginErrorReadLine_Public_Void_0;

		// Token: 0x04000587 RID: 1415
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000588 RID: 1416
		private static readonly IntPtr NativeMethodInfoPtr_createProcess_Private_Void_0;

		// Token: 0x04000589 RID: 1417
		private static readonly IntPtr NativeMethodInfoPtr_cleanup_Private_Void_0;

		// Token: 0x0400058A RID: 1418
		private static readonly IntPtr NativeMethodInfoPtr_watchStdOut_Private_Void_0;

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeMethodInfoPtr_watchStdErr_Private_Void_0;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_createMockDataReceivedEventArgs_Private_Static_DataReceivedEventArgs_String_0;

		// Token: 0x0400058D RID: 1421
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
