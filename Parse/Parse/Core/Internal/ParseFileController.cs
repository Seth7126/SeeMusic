using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Net;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000122 RID: 290
	public class ParseFileController : Object
	{
		// Token: 0x06000A92 RID: 2706 RVA: 0x00037664 File Offset: 0x00035864
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseFileController(IParseCommandRunner commandRunner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseFileController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFileController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x000376C8 File Offset: 0x000358C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025506, XrefRangeEnd = 1025560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<FileState> SaveAsync(FileState state, Stream dataStream, string sessionToken, IProgress<ParseUploadProgressEventArgs> progress, CancellationToken cancellationToken = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataStream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(progress);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFileController.NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_FileState_FileState_Stream_String_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<FileState>>(intPtr3) : null;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0003779C File Offset: 0x0003599C
		// Note: this type is marked as 'beforefieldinit'.
		static ParseFileController()
		{
			Il2CppClassPointerStore<ParseFileController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseFileController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseFileController>.NativeClassPtr);
			ParseFileController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFileController>.NativeClassPtr, "commandRunner");
			ParseFileController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFileController>.NativeClassPtr, 100664561);
			ParseFileController.NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_FileState_FileState_Stream_String_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFileController>.NativeClassPtr, 100664562);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00002409 File Offset: 0x00000609
		public ParseFileController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00037808 File Offset: 0x00035A08
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x0003783C File Offset: 0x00035A3C
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0;

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_FileState_FileState_Stream_String_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0;

		// Token: 0x02000123 RID: 291
		[ObfuscatedName("Parse.Core.Internal.ParseFileController/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique : Object
		{
			// Token: 0x06000A98 RID: 2712 RVA: 0x00037864 File Offset: 0x00035A64
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A99 RID: 2713 RVA: 0x000378B0 File Offset: 0x00035AB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025473, XrefRangeEnd = 1025504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FileState _SaveAsync_b__0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> uploadTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(uploadTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_FileState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileState>(intPtr3) : null;
				}
			}

			// Token: 0x06000A9A RID: 2714 RVA: 0x00037920 File Offset: 0x00035B20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025504, XrefRangeEnd = 1025506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<FileState> _SaveAsync_b__1(Task<FileState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_FileState_Task_1_FileState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<FileState>>(intPtr3) : null;
				}
			}

			// Token: 0x06000A9B RID: 2715 RVA: 0x00037990 File Offset: 0x00035B90
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique()
			{
				Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseFileController>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr);
				ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr, "cancellationToken");
				ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr, "state");
				ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_dataStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr, "dataStream");
				ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_oldPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr, "oldPosition");
				ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr, 100664563);
				ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_FileState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr, 100664564);
				ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_FileState_Task_1_FileState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique>.NativeClassPtr, 100664565);
			}

			// Token: 0x06000A9C RID: 2716 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002CB RID: 715
			// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00037A48 File Offset: 0x00035C48
			// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00037A7A File Offset: 0x00035C7A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170002CC RID: 716
			// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00037AB0 File Offset: 0x00035CB0
			// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00037AE4 File Offset: 0x00035CE4
			public unsafe FileState state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_state);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileState>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002CD RID: 717
			// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00037B0C File Offset: 0x00035D0C
			// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x00037B40 File Offset: 0x00035D40
			public unsafe Stream dataStream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_dataStream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_dataStream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002CE RID: 718
			// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x00037B68 File Offset: 0x00035D68
			// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x00037B90 File Offset: 0x00035D90
			public unsafe long oldPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_oldPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFileController.ObjectCompilerGeneratedNPrivateSealedCacaFistStdaInolUnique.NativeFieldInfoPtr_oldPosition)) = value;
				}
			}

			// Token: 0x0400072F RID: 1839
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000730 RID: 1840
			private static readonly IntPtr NativeFieldInfoPtr_state;

			// Token: 0x04000731 RID: 1841
			private static readonly IntPtr NativeFieldInfoPtr_dataStream;

			// Token: 0x04000732 RID: 1842
			private static readonly IntPtr NativeFieldInfoPtr_oldPosition;

			// Token: 0x04000733 RID: 1843
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000734 RID: 1844
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__0_Internal_FileState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x04000735 RID: 1845
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_FileState_Task_1_FileState_0;
		}
	}
}
