using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API.Graph;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x0200005E RID: 94
	public sealed class StorageService : Object
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00015120 File Offset: 0x00013320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123236, XrefRangeEnd = 1123251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<MemoryStream> Download(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.NativeMethodInfoPtr_Download_Public_Task_1_MemoryStream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MemoryStream>>(intPtr3) : null;
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00015190 File Offset: 0x00013390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123251, XrefRangeEnd = 1123268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> Upload(string name, MemoryStream stream, UploadType type, string mime = null, int dataUrlLimit = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataUrlLimit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.NativeMethodInfoPtr_Upload_Public_Task_1_String_String_MemoryStream_UploadType_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00015254 File Offset: 0x00013454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123268, XrefRangeEnd = 1123284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> CreateUploadURL(string name, UploadType type, string key = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.NativeMethodInfoPtr_CreateUploadURL_Public_Task_1_String_String_UploadType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000152EC File Offset: 0x000134EC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StorageService(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00015350 File Offset: 0x00013550
		// Note: this type is marked as 'beforefieldinit'.
		static StorageService()
		{
			Il2CppClassPointerStore<StorageService>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "StorageService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageService>.NativeClassPtr);
			StorageService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService>.NativeClassPtr, "client");
			StorageService.NativeMethodInfoPtr_Download_Public_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663658);
			StorageService.NativeMethodInfoPtr_Upload_Public_Task_1_String_String_MemoryStream_UploadType_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663659);
			StorageService.NativeMethodInfoPtr_CreateUploadURL_Public_Task_1_String_String_UploadType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663660);
			StorageService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663661);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00002833 File Offset: 0x00000A33
		public StorageService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x000153E4 File Offset: 0x000135E4
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00015418 File Offset: 0x00013618
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Task_1_MemoryStream_String_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Task_1_String_String_MemoryStream_UploadType_String_Int32_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_CreateUploadURL_Public_Task_1_String_String_UploadType_String_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x0200005F RID: 95
		[ObfuscatedName("NatML.API.Services.StorageService/<Download>d__0")]
		public sealed class _Download_d__0 : ValueType
		{
			// Token: 0x0600046F RID: 1135 RVA: 0x00015440 File Offset: 0x00013640
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123063, XrefRangeEnd = 1123106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._Download_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x00015488 File Offset: 0x00013688
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123106, XrefRangeEnd = 1123112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._Download_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000471 RID: 1137 RVA: 0x000154E8 File Offset: 0x000136E8
			// Note: this type is marked as 'beforefieldinit'.
			static _Download_d__0()
			{
				Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageService>.NativeClassPtr, "<Download>d__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr);
				StorageService._Download_d__0.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, "<>1__state");
				StorageService._Download_d__0.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, "<>t__builder");
				StorageService._Download_d__0.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, "url");
				StorageService._Download_d__0.NativeFieldInfoPtr_field_Public_StorageService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, "<>4__this");
				StorageService._Download_d__0.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, "<>u__1");
				StorageService._Download_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, 100663662);
				StorageService._Download_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, 100663663);
			}

			// Token: 0x06000472 RID: 1138 RVA: 0x00004243 File Offset: 0x00002443
			public _Download_d__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000473 RID: 1139 RVA: 0x0001559F File Offset: 0x0001379F
			public _Download_d__0()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr))
			{
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x06000474 RID: 1140 RVA: 0x000155B4 File Offset: 0x000137B4
			// (set) Token: 0x06000475 RID: 1141 RVA: 0x000155DC File Offset: 0x000137DC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000153 RID: 339
			// (get) Token: 0x06000476 RID: 1142 RVA: 0x00015600 File Offset: 0x00013800
			// (set) Token: 0x06000477 RID: 1143 RVA: 0x00015634 File Offset: 0x00013834
			public unsafe AsyncTaskMethodBuilder<MemoryStream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x06000478 RID: 1144 RVA: 0x0001565C File Offset: 0x0001385C
			// (set) Token: 0x06000479 RID: 1145 RVA: 0x00015685 File Offset: 0x00013885
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000155 RID: 341
			// (get) Token: 0x0600047A RID: 1146 RVA: 0x000156AC File Offset: 0x000138AC
			// (set) Token: 0x0600047B RID: 1147 RVA: 0x000156E0 File Offset: 0x000138E0
			public unsafe StorageService field_Public_StorageService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr_field_Public_StorageService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr_field_Public_StorageService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x0600047C RID: 1148 RVA: 0x00015708 File Offset: 0x00013908
			// (set) Token: 0x0600047D RID: 1149 RVA: 0x0001573C File Offset: 0x0001393C
			public unsafe TaskAwaiter<MemoryStream> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Download_d__0.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002C4 RID: 708
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040002C5 RID: 709
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040002C6 RID: 710
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x040002C7 RID: 711
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StorageService_0;

			// Token: 0x040002C8 RID: 712
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040002C9 RID: 713
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002CA RID: 714
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000060 RID: 96
		[ObfuscatedName("NatML.API.Services.StorageService/<Upload>d__1")]
		public sealed class _Upload_d__1 : ValueType
		{
			// Token: 0x0600047E RID: 1150 RVA: 0x00015764 File Offset: 0x00013964
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123112, XrefRangeEnd = 1123182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._Upload_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600047F RID: 1151 RVA: 0x000157AC File Offset: 0x000139AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123182, XrefRangeEnd = 1123188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._Upload_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000480 RID: 1152 RVA: 0x0001580C File Offset: 0x00013A0C
			// Note: this type is marked as 'beforefieldinit'.
			static _Upload_d__1()
			{
				Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageService>.NativeClassPtr, "<Upload>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr);
				StorageService._Upload_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<>1__state");
				StorageService._Upload_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<>t__builder");
				StorageService._Upload_d__1.NativeFieldInfoPtr_mime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "mime");
				StorageService._Upload_d__1.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "stream");
				StorageService._Upload_d__1.NativeFieldInfoPtr_dataUrlLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "dataUrlLimit");
				StorageService._Upload_d__1.NativeFieldInfoPtr_field_Public_StorageService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<>4__this");
				StorageService._Upload_d__1.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "name");
				StorageService._Upload_d__1.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "type");
				StorageService._Upload_d__1.NativeFieldInfoPtr__url_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<url>5__2");
				StorageService._Upload_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<>u__1");
				StorageService._Upload_d__1.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<>u__2");
				StorageService._Upload_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, 100663664);
				StorageService._Upload_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, 100663665);
			}

			// Token: 0x06000481 RID: 1153 RVA: 0x00004243 File Offset: 0x00002443
			public _Upload_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000482 RID: 1154 RVA: 0x0001593B File Offset: 0x00013B3B
			public _Upload_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000157 RID: 343
			// (get) Token: 0x06000483 RID: 1155 RVA: 0x00015950 File Offset: 0x00013B50
			// (set) Token: 0x06000484 RID: 1156 RVA: 0x00015978 File Offset: 0x00013B78
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000158 RID: 344
			// (get) Token: 0x06000485 RID: 1157 RVA: 0x0001599C File Offset: 0x00013B9C
			// (set) Token: 0x06000486 RID: 1158 RVA: 0x000159D0 File Offset: 0x00013BD0
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x06000487 RID: 1159 RVA: 0x000159F8 File Offset: 0x00013BF8
			// (set) Token: 0x06000488 RID: 1160 RVA: 0x00015A21 File Offset: 0x00013C21
			public unsafe string mime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_mime);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_mime), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x06000489 RID: 1161 RVA: 0x00015A48 File Offset: 0x00013C48
			// (set) Token: 0x0600048A RID: 1162 RVA: 0x00015A7C File Offset: 0x00013C7C
			public unsafe MemoryStream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x0600048B RID: 1163 RVA: 0x00015AA4 File Offset: 0x00013CA4
			// (set) Token: 0x0600048C RID: 1164 RVA: 0x00015ACC File Offset: 0x00013CCC
			public unsafe int dataUrlLimit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_dataUrlLimit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_dataUrlLimit)) = value;
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x0600048D RID: 1165 RVA: 0x00015AF0 File Offset: 0x00013CF0
			// (set) Token: 0x0600048E RID: 1166 RVA: 0x00015B24 File Offset: 0x00013D24
			public unsafe StorageService field_Public_StorageService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_field_Public_StorageService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_field_Public_StorageService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x0600048F RID: 1167 RVA: 0x00015B4C File Offset: 0x00013D4C
			// (set) Token: 0x06000490 RID: 1168 RVA: 0x00015B75 File Offset: 0x00013D75
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x06000491 RID: 1169 RVA: 0x00015B9C File Offset: 0x00013D9C
			// (set) Token: 0x06000492 RID: 1170 RVA: 0x00015BC4 File Offset: 0x00013DC4
			public unsafe UploadType type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_type);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_type)) = value;
				}
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x06000493 RID: 1171 RVA: 0x00015BE8 File Offset: 0x00013DE8
			// (set) Token: 0x06000494 RID: 1172 RVA: 0x00015C11 File Offset: 0x00013E11
			public unsafe string _url_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr__url_5__2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr__url_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000495 RID: 1173 RVA: 0x00015C38 File Offset: 0x00013E38
			// (set) Token: 0x06000496 RID: 1174 RVA: 0x00015C6C File Offset: 0x00013E6C
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x06000497 RID: 1175 RVA: 0x00015C94 File Offset: 0x00013E94
			// (set) Token: 0x06000498 RID: 1176 RVA: 0x00015CC6 File Offset: 0x00013EC6
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040002CB RID: 715
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040002CC RID: 716
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040002CD RID: 717
			private static readonly IntPtr NativeFieldInfoPtr_mime;

			// Token: 0x040002CE RID: 718
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x040002CF RID: 719
			private static readonly IntPtr NativeFieldInfoPtr_dataUrlLimit;

			// Token: 0x040002D0 RID: 720
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StorageService_0;

			// Token: 0x040002D1 RID: 721
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040002D2 RID: 722
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040002D3 RID: 723
			private static readonly IntPtr NativeFieldInfoPtr__url_5__2;

			// Token: 0x040002D4 RID: 724
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040002D5 RID: 725
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040002D6 RID: 726
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002D7 RID: 727
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000061 RID: 97
		[ObfuscatedName("NatML.API.Services.StorageService/<CreateUploadURL>d__2")]
		public sealed class _CreateUploadURL_d__2 : ValueType
		{
			// Token: 0x06000499 RID: 1177 RVA: 0x00015CFC File Offset: 0x00013EFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123188, XrefRangeEnd = 1123230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._CreateUploadURL_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600049A RID: 1178 RVA: 0x00015D44 File Offset: 0x00013F44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123230, XrefRangeEnd = 1123236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._CreateUploadURL_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600049B RID: 1179 RVA: 0x00015DA4 File Offset: 0x00013FA4
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateUploadURL_d__2()
			{
				Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageService>.NativeClassPtr, "<CreateUploadURL>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr);
				StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, "<>1__state");
				StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, "<>t__builder");
				StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_field_Public_StorageService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, "<>4__this");
				StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, "name");
				StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, "type");
				StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, "key");
				StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, "<>u__1");
				StorageService._CreateUploadURL_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, 100663666);
				StorageService._CreateUploadURL_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr, 100663667);
			}

			// Token: 0x0600049C RID: 1180 RVA: 0x00004243 File Offset: 0x00002443
			public _CreateUploadURL_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600049D RID: 1181 RVA: 0x00015E83 File Offset: 0x00014083
			public _CreateUploadURL_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageService._CreateUploadURL_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x0600049E RID: 1182 RVA: 0x00015E98 File Offset: 0x00014098
			// (set) Token: 0x0600049F RID: 1183 RVA: 0x00015EC0 File Offset: 0x000140C0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00015EE4 File Offset: 0x000140E4
			// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00015F18 File Offset: 0x00014118
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00015F40 File Offset: 0x00014140
			// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00015F74 File Offset: 0x00014174
			public unsafe StorageService field_Public_StorageService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_field_Public_StorageService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_field_Public_StorageService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00015F9C File Offset: 0x0001419C
			// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00015FC5 File Offset: 0x000141C5
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00015FEC File Offset: 0x000141EC
			// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00016014 File Offset: 0x00014214
			public unsafe UploadType type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_type);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_type)) = value;
				}
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00016038 File Offset: 0x00014238
			// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00016061 File Offset: 0x00014261
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x060004AA RID: 1194 RVA: 0x00016088 File Offset: 0x00014288
			// (set) Token: 0x060004AB RID: 1195 RVA: 0x000160BC File Offset: 0x000142BC
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._CreateUploadURL_d__2.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002D8 RID: 728
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040002D9 RID: 729
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040002DA RID: 730
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StorageService_0;

			// Token: 0x040002DB RID: 731
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040002DC RID: 732
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040002DD RID: 733
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x040002DE RID: 734
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040002DF RID: 735
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002E0 RID: 736
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
