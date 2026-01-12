using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x02000204 RID: 516
	public class MonoChunkStream : WebReadStream
	{
		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x00098774 File Offset: 0x00096974
		public unsafe MonoChunkParser Decoder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream.NativeMethodInfoPtr_get_Decoder_Protected_get_MonoChunkParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoChunkParser>(intPtr3) : null;
			}
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x000987CC File Offset: 0x000969CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598435, XrefRangeEnd = 598448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoChunkStream(WebOperation operation, Stream innerStream, WebHeaderCollection headers)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerStream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream.NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x00098860 File Offset: 0x00096A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598448, XrefRangeEnd = 598464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<int> ProcessReadAsync(Il2CppStructArray<byte> buffer, int offset, int size, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoChunkStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x0009891C File Offset: 0x00096B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598464, XrefRangeEnd = 598475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task FinishReading(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoChunkStream.NativeMethodInfoPtr_FinishReading_Internal_Virtual_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x0009899C File Offset: 0x00096B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598475, XrefRangeEnd = 598482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowExpectingChunkTrailer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream.NativeMethodInfoPtr_ThrowExpectingChunkTrailer_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x000989D0 File Offset: 0x00096BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598482, XrefRangeEnd = 598492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task __n__0(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream.NativeMethodInfoPtr___n__0_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x00098A44 File Offset: 0x00096C44
		// Note: this type is marked as 'beforefieldinit'.
		static MonoChunkStream()
		{
			Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "MonoChunkStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr);
			MonoChunkStream.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, "<Headers>k__BackingField");
			MonoChunkStream.NativeFieldInfoPtr_field_Private_MonoChunkParser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, "<Decoder>k__BackingField");
			MonoChunkStream.NativeMethodInfoPtr_get_Decoder_Protected_get_MonoChunkParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, 100667047);
			MonoChunkStream.NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, 100667048);
			MonoChunkStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, 100667049);
			MonoChunkStream.NativeMethodInfoPtr_FinishReading_Internal_Virtual_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, 100667050);
			MonoChunkStream.NativeMethodInfoPtr_ThrowExpectingChunkTrailer_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, 100667051);
			MonoChunkStream.NativeMethodInfoPtr___n__0_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, 100667052);
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x0008DBD0 File Offset: 0x0008BDD0
		public MonoChunkStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x00098B14 File Offset: 0x00096D14
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x00098B48 File Offset: 0x00096D48
		public unsafe WebHeaderCollection field_Private_WebHeaderCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x00098B70 File Offset: 0x00096D70
		// (set) Token: 0x06001E12 RID: 7698 RVA: 0x00098BA4 File Offset: 0x00096DA4
		public unsafe MonoChunkParser field_Private_MonoChunkParser_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream.NativeFieldInfoPtr_field_Private_MonoChunkParser_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoChunkParser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream.NativeFieldInfoPtr_field_Private_MonoChunkParser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001836 RID: 6198
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_WebHeaderCollection_0;

		// Token: 0x04001837 RID: 6199
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MonoChunkParser_0;

		// Token: 0x04001838 RID: 6200
		private static readonly IntPtr NativeMethodInfoPtr_get_Decoder_Protected_get_MonoChunkParser_0;

		// Token: 0x04001839 RID: 6201
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_WebHeaderCollection_0;

		// Token: 0x0400183A RID: 6202
		private static readonly IntPtr NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x0400183B RID: 6203
		private static readonly IntPtr NativeMethodInfoPtr_FinishReading_Internal_Virtual_Task_CancellationToken_0;

		// Token: 0x0400183C RID: 6204
		private static readonly IntPtr NativeMethodInfoPtr_ThrowExpectingChunkTrailer_Private_Static_Void_0;

		// Token: 0x0400183D RID: 6205
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Task_CancellationToken_0;

		// Token: 0x02000205 RID: 517
		[ObfuscatedName("System.Net.MonoChunkStream/<ProcessReadAsync>d__7")]
		public sealed class _ProcessReadAsync_d__7 : ValueType
		{
			// Token: 0x06001E13 RID: 7699 RVA: 0x00098BCC File Offset: 0x00096DCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598328, XrefRangeEnd = 598373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream._ProcessReadAsync_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E14 RID: 7700 RVA: 0x00098C14 File Offset: 0x00096E14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598373, XrefRangeEnd = 598379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream._ProcessReadAsync_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001E15 RID: 7701 RVA: 0x00098C74 File Offset: 0x00096E74
			// Note: this type is marked as 'beforefieldinit'.
			static _ProcessReadAsync_d__7()
			{
				Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, "<ProcessReadAsync>d__7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr);
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "<>1__state");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "<>t__builder");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "cancellationToken");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_field_Public_MonoChunkStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "<>4__this");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "buffer");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "offset");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "size");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr__moreBytes_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "<moreBytes>5__2");
				MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, "<>u__1");
				MonoChunkStream._ProcessReadAsync_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, 100667053);
				MonoChunkStream._ProcessReadAsync_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr, 100667054);
			}

			// Token: 0x06001E16 RID: 7702 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ProcessReadAsync_d__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001E17 RID: 7703 RVA: 0x00098D7B File Offset: 0x00096F7B
			public _ProcessReadAsync_d__7()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoChunkStream._ProcessReadAsync_d__7>.NativeClassPtr))
			{
			}

			// Token: 0x1700094A RID: 2378
			// (get) Token: 0x06001E18 RID: 7704 RVA: 0x00098D90 File Offset: 0x00096F90
			// (set) Token: 0x06001E19 RID: 7705 RVA: 0x00098DB8 File Offset: 0x00096FB8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700094B RID: 2379
			// (get) Token: 0x06001E1A RID: 7706 RVA: 0x00098DDC File Offset: 0x00096FDC
			// (set) Token: 0x06001E1B RID: 7707 RVA: 0x00098E10 File Offset: 0x00097010
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700094C RID: 2380
			// (get) Token: 0x06001E1C RID: 7708 RVA: 0x00098E38 File Offset: 0x00097038
			// (set) Token: 0x06001E1D RID: 7709 RVA: 0x00098E6A File Offset: 0x0009706A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700094D RID: 2381
			// (get) Token: 0x06001E1E RID: 7710 RVA: 0x00098EA0 File Offset: 0x000970A0
			// (set) Token: 0x06001E1F RID: 7711 RVA: 0x00098ED4 File Offset: 0x000970D4
			public unsafe MonoChunkStream field_Public_MonoChunkStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_field_Public_MonoChunkStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoChunkStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_field_Public_MonoChunkStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700094E RID: 2382
			// (get) Token: 0x06001E20 RID: 7712 RVA: 0x00098EFC File Offset: 0x000970FC
			// (set) Token: 0x06001E21 RID: 7713 RVA: 0x00098F30 File Offset: 0x00097130
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700094F RID: 2383
			// (get) Token: 0x06001E22 RID: 7714 RVA: 0x00098F58 File Offset: 0x00097158
			// (set) Token: 0x06001E23 RID: 7715 RVA: 0x00098F80 File Offset: 0x00097180
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000950 RID: 2384
			// (get) Token: 0x06001E24 RID: 7716 RVA: 0x00098FA4 File Offset: 0x000971A4
			// (set) Token: 0x06001E25 RID: 7717 RVA: 0x00098FCC File Offset: 0x000971CC
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x17000951 RID: 2385
			// (get) Token: 0x06001E26 RID: 7718 RVA: 0x00098FF0 File Offset: 0x000971F0
			// (set) Token: 0x06001E27 RID: 7719 RVA: 0x00099024 File Offset: 0x00097224
			public unsafe Il2CppStructArray<byte> _moreBytes_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr__moreBytes_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr__moreBytes_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000952 RID: 2386
			// (get) Token: 0x06001E28 RID: 7720 RVA: 0x0009904C File Offset: 0x0009724C
			// (set) Token: 0x06001E29 RID: 7721 RVA: 0x00099080 File Offset: 0x00097280
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._ProcessReadAsync_d__7.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400183E RID: 6206
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400183F RID: 6207
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001840 RID: 6208
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001841 RID: 6209
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MonoChunkStream_0;

			// Token: 0x04001842 RID: 6210
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04001843 RID: 6211
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04001844 RID: 6212
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x04001845 RID: 6213
			private static readonly IntPtr NativeFieldInfoPtr__moreBytes_5__2;

			// Token: 0x04001846 RID: 6214
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001847 RID: 6215
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001848 RID: 6216
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000206 RID: 518
		[ObfuscatedName("System.Net.MonoChunkStream/<FinishReading>d__8")]
		public sealed class _FinishReading_d__8 : ValueType
		{
			// Token: 0x06001E2A RID: 7722 RVA: 0x000990A8 File Offset: 0x000972A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598379, XrefRangeEnd = 598431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream._FinishReading_d__8.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E2B RID: 7723 RVA: 0x000990F0 File Offset: 0x000972F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598431, XrefRangeEnd = 598435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkStream._FinishReading_d__8.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001E2C RID: 7724 RVA: 0x00099150 File Offset: 0x00097350
			// Note: this type is marked as 'beforefieldinit'.
			static _FinishReading_d__8()
			{
				Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoChunkStream>.NativeClassPtr, "<FinishReading>d__8");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr);
				MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, "<>1__state");
				MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, "<>t__builder");
				MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_field_Public_MonoChunkStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, "<>4__this");
				MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, "cancellationToken");
				MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, "<>u__1");
				MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr__buffer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, "<buffer>5__2");
				MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, "<>u__2");
				MonoChunkStream._FinishReading_d__8.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, 100667055);
				MonoChunkStream._FinishReading_d__8.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr, 100667056);
			}

			// Token: 0x06001E2D RID: 7725 RVA: 0x000042F3 File Offset: 0x000024F3
			public _FinishReading_d__8(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001E2E RID: 7726 RVA: 0x0009922F File Offset: 0x0009742F
			public _FinishReading_d__8()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoChunkStream._FinishReading_d__8>.NativeClassPtr))
			{
			}

			// Token: 0x17000953 RID: 2387
			// (get) Token: 0x06001E2F RID: 7727 RVA: 0x00099244 File Offset: 0x00097444
			// (set) Token: 0x06001E30 RID: 7728 RVA: 0x0009926C File Offset: 0x0009746C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000954 RID: 2388
			// (get) Token: 0x06001E31 RID: 7729 RVA: 0x00099290 File Offset: 0x00097490
			// (set) Token: 0x06001E32 RID: 7730 RVA: 0x000992C2 File Offset: 0x000974C2
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000955 RID: 2389
			// (get) Token: 0x06001E33 RID: 7731 RVA: 0x000992F8 File Offset: 0x000974F8
			// (set) Token: 0x06001E34 RID: 7732 RVA: 0x0009932C File Offset: 0x0009752C
			public unsafe MonoChunkStream field_Public_MonoChunkStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_field_Public_MonoChunkStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoChunkStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_field_Public_MonoChunkStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000956 RID: 2390
			// (get) Token: 0x06001E35 RID: 7733 RVA: 0x00099354 File Offset: 0x00097554
			// (set) Token: 0x06001E36 RID: 7734 RVA: 0x00099386 File Offset: 0x00097586
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000957 RID: 2391
			// (get) Token: 0x06001E37 RID: 7735 RVA: 0x000993BC File Offset: 0x000975BC
			// (set) Token: 0x06001E38 RID: 7736 RVA: 0x000993EE File Offset: 0x000975EE
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000958 RID: 2392
			// (get) Token: 0x06001E39 RID: 7737 RVA: 0x00099424 File Offset: 0x00097624
			// (set) Token: 0x06001E3A RID: 7738 RVA: 0x00099458 File Offset: 0x00097658
			public unsafe Il2CppStructArray<byte> _buffer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr__buffer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr__buffer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000959 RID: 2393
			// (get) Token: 0x06001E3B RID: 7739 RVA: 0x00099480 File Offset: 0x00097680
			// (set) Token: 0x06001E3C RID: 7740 RVA: 0x000994B4 File Offset: 0x000976B4
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkStream._FinishReading_d__8.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001849 RID: 6217
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400184A RID: 6218
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400184B RID: 6219
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MonoChunkStream_0;

			// Token: 0x0400184C RID: 6220
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400184D RID: 6221
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400184E RID: 6222
			private static readonly IntPtr NativeFieldInfoPtr__buffer_5__2;

			// Token: 0x0400184F RID: 6223
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001850 RID: 6224
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001851 RID: 6225
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
