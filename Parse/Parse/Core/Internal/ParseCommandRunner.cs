using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x0200010F RID: 271
	public class ParseCommandRunner : Object
	{
		// Token: 0x060009EC RID: 2540 RVA: 0x000345F4 File Offset: 0x000327F4
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCommandRunner(IHttpClient httpClient, IInstallationIdController installationIdController)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(httpClient);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(installationIdController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.NativeMethodInfoPtr__ctor_Public_Void_IHttpClient_IInstallationIdController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00034670 File Offset: 0x00032870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024381, XrefRangeEnd = 1024403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> RunCommandAsync(ParseCommand command, IProgress<ParseUploadProgressEventArgs> uploadProgress = null, IProgress<ParseDownloadProgressEventArgs> downloadProgress = null, CancellationToken cancellationToken = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(command);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uploadProgress);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(downloadProgress);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.NativeMethodInfoPtr_RunCommandAsync_Public_Virtual_Final_New_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_ParseCommand_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr3) : null;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0003472C File Offset: 0x0003292C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1024541, RefRangeEnd = 1024542, XrefRangeStart = 1024403, XrefRangeEnd = 1024541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseCommand> PrepareCommand(ParseCommand command)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(command);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.NativeMethodInfoPtr_PrepareCommand_Private_Task_1_ParseCommand_ParseCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseCommand>>(intPtr3) : null;
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0003479C File Offset: 0x0003299C
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCommandRunner()
		{
			Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseCommandRunner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr);
			ParseCommandRunner.NativeFieldInfoPtr_httpClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr, "httpClient");
			ParseCommandRunner.NativeFieldInfoPtr_installationIdController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr, "installationIdController");
			ParseCommandRunner.NativeMethodInfoPtr__ctor_Public_Void_IHttpClient_IInstallationIdController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr, 100664488);
			ParseCommandRunner.NativeMethodInfoPtr_RunCommandAsync_Public_Virtual_Final_New_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_ParseCommand_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr, 100664489);
			ParseCommandRunner.NativeMethodInfoPtr_PrepareCommand_Private_Task_1_ParseCommand_ParseCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr, 100664490);
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00002409 File Offset: 0x00000609
		public ParseCommandRunner(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00034830 File Offset: 0x00032A30
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x00034864 File Offset: 0x00032A64
		public unsafe IHttpClient httpClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.NativeFieldInfoPtr_httpClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IHttpClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.NativeFieldInfoPtr_httpClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0003488C File Offset: 0x00032A8C
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x000348C0 File Offset: 0x00032AC0
		public unsafe IInstallationIdController installationIdController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.NativeFieldInfoPtr_installationIdController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInstallationIdController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.NativeFieldInfoPtr_installationIdController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeFieldInfoPtr_httpClient;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeFieldInfoPtr_installationIdController;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IHttpClient_IInstallationIdController_0;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeMethodInfoPtr_RunCommandAsync_Public_Virtual_Final_New_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_ParseCommand_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCommand_Private_Task_1_ParseCommand_ParseCommand_0;

		// Token: 0x02000110 RID: 272
		[ObfuscatedName("Parse.Core.Internal.ParseCommandRunner/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique : Object
		{
			// Token: 0x060009F5 RID: 2549 RVA: 0x000348E8 File Offset: 0x00032AE8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009F6 RID: 2550 RVA: 0x00034934 File Offset: 0x00032B34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024327, XrefRangeEnd = 1024345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> _RunCommandAsync_b__0(Task<ParseCommand> commandTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeMethodInfoPtr__RunCommandAsync_b__0_Internal_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_ParseCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr3) : null;
				}
			}

			// Token: 0x060009F7 RID: 2551 RVA: 0x000349A4 File Offset: 0x00032BA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024345, XrefRangeEnd = 1024367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Tuple<HttpStatusCode, IDictionary<string, Object>> _RunCommandAsync_b__1(Task<Tuple<HttpStatusCode, string>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeMethodInfoPtr__RunCommandAsync_b__1_Internal_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_Tuple_2_HttpStatusCode_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tuple<HttpStatusCode, IDictionary<string, Object>>>(intPtr3) : null;
				}
			}

			// Token: 0x060009F8 RID: 2552 RVA: 0x00034A14 File Offset: 0x00032C14
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique()
			{
				Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr);
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_field_Public_ParseCommandRunner_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, "<>4__this");
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_uploadProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, "uploadProgress");
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_downloadProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, "downloadProgress");
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, "cancellationToken");
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, "<>9__1");
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, 100664491);
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeMethodInfoPtr__RunCommandAsync_b__0_Internal_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_ParseCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, 100664492);
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeMethodInfoPtr__RunCommandAsync_b__1_Internal_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_Tuple_2_HttpStatusCode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique>.NativeClassPtr, 100664493);
			}

			// Token: 0x060009F9 RID: 2553 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002A7 RID: 679
			// (get) Token: 0x060009FA RID: 2554 RVA: 0x00034AE0 File Offset: 0x00032CE0
			// (set) Token: 0x060009FB RID: 2555 RVA: 0x00034B14 File Offset: 0x00032D14
			public unsafe ParseCommandRunner field_Public_ParseCommandRunner_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_field_Public_ParseCommandRunner_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCommandRunner>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_field_Public_ParseCommandRunner_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A8 RID: 680
			// (get) Token: 0x060009FC RID: 2556 RVA: 0x00034B3C File Offset: 0x00032D3C
			// (set) Token: 0x060009FD RID: 2557 RVA: 0x00034B70 File Offset: 0x00032D70
			public unsafe IProgress<ParseUploadProgressEventArgs> uploadProgress
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_uploadProgress);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProgress<ParseUploadProgressEventArgs>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_uploadProgress), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A9 RID: 681
			// (get) Token: 0x060009FE RID: 2558 RVA: 0x00034B98 File Offset: 0x00032D98
			// (set) Token: 0x060009FF RID: 2559 RVA: 0x00034BCC File Offset: 0x00032DCC
			public unsafe IProgress<ParseDownloadProgressEventArgs> downloadProgress
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_downloadProgress);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProgress<ParseDownloadProgressEventArgs>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_downloadProgress), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002AA RID: 682
			// (get) Token: 0x06000A00 RID: 2560 RVA: 0x00034BF4 File Offset: 0x00032DF4
			// (set) Token: 0x06000A01 RID: 2561 RVA: 0x00034C26 File Offset: 0x00032E26
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170002AB RID: 683
			// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00034C5C File Offset: 0x00032E5C
			// (set) Token: 0x06000A03 RID: 2563 RVA: 0x00034C90 File Offset: 0x00032E90
			public unsafe Func<Task<Tuple<HttpStatusCode, string>>, Tuple<HttpStatusCode, IDictionary<string, Object>>> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, string>>, Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaIP1upPadoIP1CacaUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006CE RID: 1742
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseCommandRunner_0;

			// Token: 0x040006CF RID: 1743
			private static readonly IntPtr NativeFieldInfoPtr_uploadProgress;

			// Token: 0x040006D0 RID: 1744
			private static readonly IntPtr NativeFieldInfoPtr_downloadProgress;

			// Token: 0x040006D1 RID: 1745
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040006D2 RID: 1746
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x040006D3 RID: 1747
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeMethodInfoPtr__RunCommandAsync_b__0_Internal_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_ParseCommand_0;

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeMethodInfoPtr__RunCommandAsync_b__1_Internal_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_Tuple_2_HttpStatusCode_String_0;
		}

		// Token: 0x02000111 RID: 273
		[ObfuscatedName("Parse.Core.Internal.ParseCommandRunner/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaneUnique : Object
		{
			// Token: 0x06000A04 RID: 2564 RVA: 0x00034CB8 File Offset: 0x00032EB8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaneUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A05 RID: 2565 RVA: 0x00034D04 File Offset: 0x00032F04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024367, XrefRangeEnd = 1024381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseCommand _PrepareCommand_b__0(Task<Nullable<Guid>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique.NativeMethodInfoPtr__PrepareCommand_b__0_Internal_ParseCommand_Task_1_Nullable_1_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseCommand>(intPtr3) : null;
				}
			}

			// Token: 0x06000A06 RID: 2566 RVA: 0x00034D74 File Offset: 0x00032F74
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaneUnique()
			{
				Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCommandRunner>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique>.NativeClassPtr);
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique.NativeFieldInfoPtr_newCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique>.NativeClassPtr, "newCommand");
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique>.NativeClassPtr, 100664494);
				ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique.NativeMethodInfoPtr__PrepareCommand_b__0_Internal_ParseCommand_Task_1_Nullable_1_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique>.NativeClassPtr, 100664495);
			}

			// Token: 0x06000A07 RID: 2567 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaneUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002AC RID: 684
			// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00034DDC File Offset: 0x00032FDC
			// (set) Token: 0x06000A09 RID: 2569 RVA: 0x00034E10 File Offset: 0x00033010
			public unsafe ParseCommand newCommand
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique.NativeFieldInfoPtr_newCommand);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommandRunner.ObjectCompilerGeneratedNPrivateSealedPaneUnique.NativeFieldInfoPtr_newCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006D6 RID: 1750
			private static readonly IntPtr NativeFieldInfoPtr_newCommand;

			// Token: 0x040006D7 RID: 1751
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006D8 RID: 1752
			private static readonly IntPtr NativeMethodInfoPtr__PrepareCommand_b__0_Internal_ParseCommand_Task_1_Nullable_1_Guid_0;
		}
	}
}
