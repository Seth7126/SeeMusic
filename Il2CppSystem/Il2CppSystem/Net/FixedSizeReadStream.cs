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
	// Token: 0x020001F0 RID: 496
	public class FixedSizeReadStream : WebReadStream
	{
		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x0009015C File Offset: 0x0008E35C
		public unsafe long ContentLength
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedSizeReadStream.NativeMethodInfoPtr_get_ContentLength_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x000901AC File Offset: 0x0008E3AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596808, RefRangeEnd = 596809, XrefRangeStart = 596807, XrefRangeEnd = 596808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FixedSizeReadStream(WebOperation operation, Stream innerStream, long contentLength)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerStream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contentLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedSizeReadStream.NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x0009023C File Offset: 0x0008E43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596809, XrefRangeEnd = 596825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FixedSizeReadStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x000902F8 File Offset: 0x0008E4F8
		// Note: this type is marked as 'beforefieldinit'.
		static FixedSizeReadStream()
		{
			Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "FixedSizeReadStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr);
			FixedSizeReadStream.NativeFieldInfoPtr_field_Private_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr, "<ContentLength>k__BackingField");
			FixedSizeReadStream.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr, "position");
			FixedSizeReadStream.NativeMethodInfoPtr_get_ContentLength_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr, 100666889);
			FixedSizeReadStream.NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr, 100666890);
			FixedSizeReadStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr, 100666891);
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x0008DBD0 File Offset: 0x0008BDD0
		public FixedSizeReadStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x0009038C File Offset: 0x0008E58C
		// (set) Token: 0x06001C37 RID: 7223 RVA: 0x000903B4 File Offset: 0x0008E5B4
		public unsafe long field_Private_Int64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream.NativeFieldInfoPtr_field_Private_Int64_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream.NativeFieldInfoPtr_field_Private_Int64_0)) = value;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001C38 RID: 7224 RVA: 0x000903D8 File Offset: 0x0008E5D8
		// (set) Token: 0x06001C39 RID: 7225 RVA: 0x00090400 File Offset: 0x0008E600
		public unsafe long position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x04001702 RID: 5890
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_0;

		// Token: 0x04001703 RID: 5891
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04001704 RID: 5892
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentLength_Public_get_Int64_0;

		// Token: 0x04001705 RID: 5893
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WebOperation_Stream_Int64_0;

		// Token: 0x04001706 RID: 5894
		private static readonly IntPtr NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x020001F1 RID: 497
		[ObfuscatedName("System.Net.FixedSizeReadStream/<ProcessReadAsync>d__5")]
		public sealed class _ProcessReadAsync_d__5 : ValueType
		{
			// Token: 0x06001C3A RID: 7226 RVA: 0x00090424 File Offset: 0x0008E624
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596767, XrefRangeEnd = 596801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedSizeReadStream._ProcessReadAsync_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C3B RID: 7227 RVA: 0x0009046C File Offset: 0x0008E66C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596801, XrefRangeEnd = 596807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedSizeReadStream._ProcessReadAsync_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001C3C RID: 7228 RVA: 0x000904CC File Offset: 0x0008E6CC
			// Note: this type is marked as 'beforefieldinit'.
			static _ProcessReadAsync_d__5()
			{
				Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FixedSizeReadStream>.NativeClassPtr, "<ProcessReadAsync>d__5");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr);
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "<>1__state");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "<>t__builder");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "cancellationToken");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_field_Public_FixedSizeReadStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "<>4__this");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "size");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "buffer");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "offset");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, "<>u__1");
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, 100666892);
				FixedSizeReadStream._ProcessReadAsync_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr, 100666893);
			}

			// Token: 0x06001C3D RID: 7229 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ProcessReadAsync_d__5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001C3E RID: 7230 RVA: 0x000905BF File Offset: 0x0008E7BF
			public _ProcessReadAsync_d__5()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FixedSizeReadStream._ProcessReadAsync_d__5>.NativeClassPtr))
			{
			}

			// Token: 0x17000887 RID: 2183
			// (get) Token: 0x06001C3F RID: 7231 RVA: 0x000905D4 File Offset: 0x0008E7D4
			// (set) Token: 0x06001C40 RID: 7232 RVA: 0x000905FC File Offset: 0x0008E7FC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000888 RID: 2184
			// (get) Token: 0x06001C41 RID: 7233 RVA: 0x00090620 File Offset: 0x0008E820
			// (set) Token: 0x06001C42 RID: 7234 RVA: 0x00090654 File Offset: 0x0008E854
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000889 RID: 2185
			// (get) Token: 0x06001C43 RID: 7235 RVA: 0x0009067C File Offset: 0x0008E87C
			// (set) Token: 0x06001C44 RID: 7236 RVA: 0x000906AE File Offset: 0x0008E8AE
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700088A RID: 2186
			// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000906E4 File Offset: 0x0008E8E4
			// (set) Token: 0x06001C46 RID: 7238 RVA: 0x00090718 File Offset: 0x0008E918
			public unsafe FixedSizeReadStream field_Public_FixedSizeReadStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_field_Public_FixedSizeReadStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FixedSizeReadStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_field_Public_FixedSizeReadStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700088B RID: 2187
			// (get) Token: 0x06001C47 RID: 7239 RVA: 0x00090740 File Offset: 0x0008E940
			// (set) Token: 0x06001C48 RID: 7240 RVA: 0x00090768 File Offset: 0x0008E968
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x1700088C RID: 2188
			// (get) Token: 0x06001C49 RID: 7241 RVA: 0x0009078C File Offset: 0x0008E98C
			// (set) Token: 0x06001C4A RID: 7242 RVA: 0x000907C0 File Offset: 0x0008E9C0
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700088D RID: 2189
			// (get) Token: 0x06001C4B RID: 7243 RVA: 0x000907E8 File Offset: 0x0008E9E8
			// (set) Token: 0x06001C4C RID: 7244 RVA: 0x00090810 File Offset: 0x0008EA10
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x1700088E RID: 2190
			// (get) Token: 0x06001C4D RID: 7245 RVA: 0x00090834 File Offset: 0x0008EA34
			// (set) Token: 0x06001C4E RID: 7246 RVA: 0x00090868 File Offset: 0x0008EA68
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedSizeReadStream._ProcessReadAsync_d__5.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001707 RID: 5895
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001708 RID: 5896
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001709 RID: 5897
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400170A RID: 5898
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FixedSizeReadStream_0;

			// Token: 0x0400170B RID: 5899
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x0400170C RID: 5900
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x0400170D RID: 5901
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x0400170E RID: 5902
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400170F RID: 5903
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001710 RID: 5904
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
