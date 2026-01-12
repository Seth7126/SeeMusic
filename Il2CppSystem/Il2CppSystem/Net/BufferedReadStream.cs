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
	// Token: 0x020001E5 RID: 485
	public class BufferedReadStream : WebReadStream
	{
		// Token: 0x06001BB5 RID: 7093 RVA: 0x0008D95C File Offset: 0x0008BB5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 596150, RefRangeEnd = 596154, XrefRangeStart = 596148, XrefRangeEnd = 596150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferedReadStream(WebOperation operation, Stream innerStream, BufferOffsetSize readBuffer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerStream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(readBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedReadStream.NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x0008D9F0 File Offset: 0x0008BBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596154, XrefRangeEnd = 596170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BufferedReadStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x0008DAAC File Offset: 0x0008BCAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596171, RefRangeEnd = 596172, XrefRangeStart = 596170, XrefRangeEnd = 596171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadFromBuffer(Il2CppStructArray<byte> buffer, int offset, int size, out int result)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedReadStream.NativeMethodInfoPtr_TryReadFromBuffer_Internal_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x0008DB50 File Offset: 0x0008BD50
		// Note: this type is marked as 'beforefieldinit'.
		static BufferedReadStream()
		{
			Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "BufferedReadStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr);
			BufferedReadStream.NativeFieldInfoPtr_readBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr, "readBuffer");
			BufferedReadStream.NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr, 100666828);
			BufferedReadStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr, 100666829);
			BufferedReadStream.NativeMethodInfoPtr_TryReadFromBuffer_Internal_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr, 100666830);
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x0008DBD0 File Offset: 0x0008BDD0
		public BufferedReadStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x0008DBDC File Offset: 0x0008BDDC
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x0008DC10 File Offset: 0x0008BE10
		public unsafe BufferOffsetSize readBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream.NativeFieldInfoPtr_readBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream.NativeFieldInfoPtr_readBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016AB RID: 5803
		private static readonly IntPtr NativeFieldInfoPtr_readBuffer;

		// Token: 0x040016AC RID: 5804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_BufferOffsetSize_0;

		// Token: 0x040016AD RID: 5805
		private static readonly IntPtr NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x040016AE RID: 5806
		private static readonly IntPtr NativeMethodInfoPtr_TryReadFromBuffer_Internal_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0;

		// Token: 0x020001E6 RID: 486
		[ObfuscatedName("System.Net.BufferedReadStream/<ProcessReadAsync>d__2")]
		public sealed class _ProcessReadAsync_d__2 : ValueType
		{
			// Token: 0x06001BBC RID: 7100 RVA: 0x0008DC38 File Offset: 0x0008BE38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596110, XrefRangeEnd = 596142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedReadStream._ProcessReadAsync_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001BBD RID: 7101 RVA: 0x0008DC80 File Offset: 0x0008BE80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596142, XrefRangeEnd = 596148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedReadStream._ProcessReadAsync_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001BBE RID: 7102 RVA: 0x0008DCE0 File Offset: 0x0008BEE0
			// Note: this type is marked as 'beforefieldinit'.
			static _ProcessReadAsync_d__2()
			{
				Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BufferedReadStream>.NativeClassPtr, "<ProcessReadAsync>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr);
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "<>1__state");
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "<>t__builder");
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "cancellationToken");
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_field_Public_BufferedReadStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "<>4__this");
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "size");
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "buffer");
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "offset");
				BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, "<>u__1");
				BufferedReadStream._ProcessReadAsync_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, 100666831);
				BufferedReadStream._ProcessReadAsync_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr, 100666832);
			}

			// Token: 0x06001BBF RID: 7103 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ProcessReadAsync_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001BC0 RID: 7104 RVA: 0x0008DDD3 File Offset: 0x0008BFD3
			public _ProcessReadAsync_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedReadStream._ProcessReadAsync_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x17000860 RID: 2144
			// (get) Token: 0x06001BC1 RID: 7105 RVA: 0x0008DDE8 File Offset: 0x0008BFE8
			// (set) Token: 0x06001BC2 RID: 7106 RVA: 0x0008DE10 File Offset: 0x0008C010
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000861 RID: 2145
			// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x0008DE34 File Offset: 0x0008C034
			// (set) Token: 0x06001BC4 RID: 7108 RVA: 0x0008DE68 File Offset: 0x0008C068
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000862 RID: 2146
			// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x0008DE90 File Offset: 0x0008C090
			// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x0008DEC2 File Offset: 0x0008C0C2
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000863 RID: 2147
			// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x0008DEF8 File Offset: 0x0008C0F8
			// (set) Token: 0x06001BC8 RID: 7112 RVA: 0x0008DF2C File Offset: 0x0008C12C
			public unsafe BufferedReadStream field_Public_BufferedReadStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_field_Public_BufferedReadStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferedReadStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_field_Public_BufferedReadStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000864 RID: 2148
			// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x0008DF54 File Offset: 0x0008C154
			// (set) Token: 0x06001BCA RID: 7114 RVA: 0x0008DF7C File Offset: 0x0008C17C
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x17000865 RID: 2149
			// (get) Token: 0x06001BCB RID: 7115 RVA: 0x0008DFA0 File Offset: 0x0008C1A0
			// (set) Token: 0x06001BCC RID: 7116 RVA: 0x0008DFD4 File Offset: 0x0008C1D4
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000866 RID: 2150
			// (get) Token: 0x06001BCD RID: 7117 RVA: 0x0008DFFC File Offset: 0x0008C1FC
			// (set) Token: 0x06001BCE RID: 7118 RVA: 0x0008E024 File Offset: 0x0008C224
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000867 RID: 2151
			// (get) Token: 0x06001BCF RID: 7119 RVA: 0x0008E048 File Offset: 0x0008C248
			// (set) Token: 0x06001BD0 RID: 7120 RVA: 0x0008E07C File Offset: 0x0008C27C
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedReadStream._ProcessReadAsync_d__2.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040016AF RID: 5807
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040016B0 RID: 5808
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040016B1 RID: 5809
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040016B2 RID: 5810
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BufferedReadStream_0;

			// Token: 0x040016B3 RID: 5811
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x040016B4 RID: 5812
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x040016B5 RID: 5813
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x040016B6 RID: 5814
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040016B7 RID: 5815
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040016B8 RID: 5816
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
