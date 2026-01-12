using System;
using Function.Graph;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Function.Services
{
	// Token: 0x0200003F RID: 63
	public sealed class StorageService : Object
	{
		// Token: 0x0600027C RID: 636 RVA: 0x0000AE74 File Offset: 0x00009074
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1142535, RefRangeEnd = 1142538, XrefRangeStart = 1142520, XrefRangeEnd = 1142535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x0600027D RID: 637 RVA: 0x0000AEE4 File Offset: 0x000090E4
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1142556, RefRangeEnd = 1142582, XrefRangeStart = 1142538, XrefRangeEnd = 1142556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> Upload(string name, Stream stream, UploadType type, string mime = null, int dataUrlLimit = 0, string key = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataUrlLimit;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.NativeMethodInfoPtr_Upload_Public_Task_1_String_String_Stream_UploadType_String_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000AFC0 File Offset: 0x000091C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1142607, RefRangeEnd = 1142608, XrefRangeStart = 1142582, XrefRangeEnd = 1142607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> CreateUploadUrl(string name, UploadType type, string key = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.NativeMethodInfoPtr_CreateUploadUrl_Public_Task_1_String_String_UploadType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000B058 File Offset: 0x00009258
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

		// Token: 0x06000280 RID: 640 RVA: 0x0000B0BC File Offset: 0x000092BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1142611, RefRangeEnd = 1142613, XrefRangeStart = 1142608, XrefRangeEnd = 1142611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ReadStream(Stream stream)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.NativeMethodInfoPtr_ReadStream_Internal_Static_Il2CppStructArray_1_Byte_Stream_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000B11C File Offset: 0x0000931C
		// Note: this type is marked as 'beforefieldinit'.
		static StorageService()
		{
			Il2CppClassPointerStore<StorageService>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Services", "StorageService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageService>.NativeClassPtr);
			StorageService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService>.NativeClassPtr, "client");
			StorageService.NativeMethodInfoPtr_Download_Public_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663400);
			StorageService.NativeMethodInfoPtr_Upload_Public_Task_1_String_String_Stream_UploadType_String_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663401);
			StorageService.NativeMethodInfoPtr_CreateUploadUrl_Public_Task_1_String_String_UploadType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663402);
			StorageService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663403);
			StorageService.NativeMethodInfoPtr_ReadStream_Internal_Static_Il2CppStructArray_1_Byte_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService>.NativeClassPtr, 100663404);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000025B8 File Offset: 0x000007B8
		public StorageService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000B1C4 File Offset: 0x000093C4
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000B1F8 File Offset: 0x000093F8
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

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Task_1_MemoryStream_String_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Task_1_String_String_Stream_UploadType_String_Int32_String_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_CreateUploadUrl_Public_Task_1_String_String_UploadType_String_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_ReadStream_Internal_Static_Il2CppStructArray_1_Byte_Stream_0;

		// Token: 0x02000040 RID: 64
		public sealed class CreateUploadUrlInput : Object
		{
			// Token: 0x06000285 RID: 645 RVA: 0x0000B220 File Offset: 0x00009420
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreateUploadUrlInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageService.CreateUploadUrlInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService.CreateUploadUrlInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000286 RID: 646 RVA: 0x0000B26C File Offset: 0x0000946C
			// Note: this type is marked as 'beforefieldinit'.
			static CreateUploadUrlInput()
			{
				Il2CppClassPointerStore<StorageService.CreateUploadUrlInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StorageService>.NativeClassPtr, "CreateUploadUrlInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StorageService.CreateUploadUrlInput>.NativeClassPtr);
				StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService.CreateUploadUrlInput>.NativeClassPtr, "name");
				StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService.CreateUploadUrlInput>.NativeClassPtr, "type");
				StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService.CreateUploadUrlInput>.NativeClassPtr, "key");
				StorageService.CreateUploadUrlInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService.CreateUploadUrlInput>.NativeClassPtr, 100663405);
			}

			// Token: 0x06000287 RID: 647 RVA: 0x000025B8 File Offset: 0x000007B8
			public CreateUploadUrlInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000288 RID: 648 RVA: 0x0000B2E8 File Offset: 0x000094E8
			// (set) Token: 0x06000289 RID: 649 RVA: 0x0000B311 File Offset: 0x00009511
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x0600028A RID: 650 RVA: 0x0000B338 File Offset: 0x00009538
			// (set) Token: 0x0600028B RID: 651 RVA: 0x0000B360 File Offset: 0x00009560
			public unsafe UploadType type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_type);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_type)) = value;
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x0600028C RID: 652 RVA: 0x0000B384 File Offset: 0x00009584
			// (set) Token: 0x0600028D RID: 653 RVA: 0x0000B3AD File Offset: 0x000095AD
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService.CreateUploadUrlInput.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x04000168 RID: 360
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000041 RID: 65
		[ObfuscatedName("Function.Services.StorageService/<Download>d__0")]
		public sealed class _Download_d__0 : ValueType
		{
			// Token: 0x0600028E RID: 654 RVA: 0x0000B3D4 File Offset: 0x000095D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142409, XrefRangeEnd = 1142452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._Download_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600028F RID: 655 RVA: 0x0000B41C File Offset: 0x0000961C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142452, XrefRangeEnd = 1142458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

			// Token: 0x06000290 RID: 656 RVA: 0x0000B47C File Offset: 0x0000967C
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
				StorageService._Download_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, 100663406);
				StorageService._Download_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr, 100663407);
			}

			// Token: 0x06000291 RID: 657 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Download_d__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000292 RID: 658 RVA: 0x0000B533 File Offset: 0x00009733
			public _Download_d__0()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageService._Download_d__0>.NativeClassPtr))
			{
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06000293 RID: 659 RVA: 0x0000B548 File Offset: 0x00009748
			// (set) Token: 0x06000294 RID: 660 RVA: 0x0000B570 File Offset: 0x00009770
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

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000295 RID: 661 RVA: 0x0000B594 File Offset: 0x00009794
			// (set) Token: 0x06000296 RID: 662 RVA: 0x0000B5C8 File Offset: 0x000097C8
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

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000297 RID: 663 RVA: 0x0000B5F0 File Offset: 0x000097F0
			// (set) Token: 0x06000298 RID: 664 RVA: 0x0000B619 File Offset: 0x00009819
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

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000299 RID: 665 RVA: 0x0000B640 File Offset: 0x00009840
			// (set) Token: 0x0600029A RID: 666 RVA: 0x0000B674 File Offset: 0x00009874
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

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x0600029B RID: 667 RVA: 0x0000B69C File Offset: 0x0000989C
			// (set) Token: 0x0600029C RID: 668 RVA: 0x0000B6D0 File Offset: 0x000098D0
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

			// Token: 0x04000169 RID: 361
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400016A RID: 362
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400016B RID: 363
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x0400016C RID: 364
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StorageService_0;

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("Function.Services.StorageService/<Upload>d__1")]
		public sealed class _Upload_d__1 : ValueType
		{
			// Token: 0x0600029D RID: 669 RVA: 0x0000B6F8 File Offset: 0x000098F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142458, XrefRangeEnd = 1142514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StorageService._Upload_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600029E RID: 670 RVA: 0x0000B740 File Offset: 0x00009940
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142514, XrefRangeEnd = 1142520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

			// Token: 0x0600029F RID: 671 RVA: 0x0000B7A0 File Offset: 0x000099A0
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
				StorageService._Upload_d__1.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "key");
				StorageService._Upload_d__1.NativeFieldInfoPtr__url_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<url>5__2");
				StorageService._Upload_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<>u__1");
				StorageService._Upload_d__1.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, "<>u__2");
				StorageService._Upload_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, 100663408);
				StorageService._Upload_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr, 100663409);
			}

			// Token: 0x060002A0 RID: 672 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Upload_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002A1 RID: 673 RVA: 0x0000B8E3 File Offset: 0x00009AE3
			public _Upload_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StorageService._Upload_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000B8F8 File Offset: 0x00009AF8
			// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000B920 File Offset: 0x00009B20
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

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000B944 File Offset: 0x00009B44
			// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000B978 File Offset: 0x00009B78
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

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000B9A0 File Offset: 0x00009BA0
			// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000B9C9 File Offset: 0x00009BC9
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

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000B9F0 File Offset: 0x00009BF0
			// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000BA24 File Offset: 0x00009C24
			public unsafe Stream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x060002AA RID: 682 RVA: 0x0000BA4C File Offset: 0x00009C4C
			// (set) Token: 0x060002AB RID: 683 RVA: 0x0000BA74 File Offset: 0x00009C74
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

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x060002AC RID: 684 RVA: 0x0000BA98 File Offset: 0x00009C98
			// (set) Token: 0x060002AD RID: 685 RVA: 0x0000BACC File Offset: 0x00009CCC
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

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x060002AE RID: 686 RVA: 0x0000BAF4 File Offset: 0x00009CF4
			// (set) Token: 0x060002AF RID: 687 RVA: 0x0000BB1D File Offset: 0x00009D1D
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

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000BB44 File Offset: 0x00009D44
			// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000BB6C File Offset: 0x00009D6C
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

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000BB90 File Offset: 0x00009D90
			// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000BBB9 File Offset: 0x00009DB9
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StorageService._Upload_d__1.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000BBE0 File Offset: 0x00009DE0
			// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000BC09 File Offset: 0x00009E09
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

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000BC30 File Offset: 0x00009E30
			// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000BC64 File Offset: 0x00009E64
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

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000BC8C File Offset: 0x00009E8C
			// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000BCBE File Offset: 0x00009EBE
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

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeFieldInfoPtr_mime;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeFieldInfoPtr_dataUrlLimit;

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StorageService_0;

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeFieldInfoPtr__url_5__2;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
