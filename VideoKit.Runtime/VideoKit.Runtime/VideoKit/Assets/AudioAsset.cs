using System;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace VideoKit.Assets
{
	// Token: 0x02000087 RID: 135
	public sealed class AudioAsset : MediaAsset
	{
		// Token: 0x06000664 RID: 1636 RVA: 0x0001EBF8 File Offset: 0x0001CDF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113437, XrefRangeEnd = 1113451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> Caption()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioAsset.NativeMethodInfoPtr_Caption_Public_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001EC50 File Offset: 0x0001CE50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113451, XrefRangeEnd = 1113465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<Value> ToValue(int minUploadSize = 4096)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minUploadSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001ECB8 File Offset: 0x0001CEB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1113467, RefRangeEnd = 1113468, XrefRangeStart = 1113465, XrefRangeEnd = 1113467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioAsset(string path, int sampleRate, int channelCount, float duration)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001ED54 File Offset: 0x0001CF54
		// Note: this type is marked as 'beforefieldinit'.
		static AudioAsset()
		{
			Il2CppClassPointerStore<AudioAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Assets", "AudioAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr);
			AudioAsset.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, "sampleRate");
			AudioAsset.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, "channelCount");
			AudioAsset.NativeFieldInfoPtr_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, "duration");
			AudioAsset.NativeMethodInfoPtr_Caption_Public_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, 100663922);
			AudioAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, 100663923);
			AudioAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, 100663924);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		public AudioAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0001EE08 File Offset: 0x0001D008
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0001EE30 File Offset: 0x0001D030
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0001EE54 File Offset: 0x0001D054
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0001EE7C File Offset: 0x0001D07C
		public unsafe int channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset.NativeFieldInfoPtr_channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset.NativeFieldInfoPtr_channelCount)) = value;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0001EEA0 File Offset: 0x0001D0A0
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0001EEC8 File Offset: 0x0001D0C8
		public unsafe float duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset.NativeFieldInfoPtr_duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset.NativeFieldInfoPtr_duration)) = value;
			}
		}

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeFieldInfoPtr_channelCount;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeFieldInfoPtr_duration;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_Caption_Public_Task_1_String_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Single_0;

		// Token: 0x02000088 RID: 136
		[ObfuscatedName("VideoKit.Assets.AudioAsset/<Caption>d__3")]
		public sealed class _Caption_d__3 : ValueType
		{
			// Token: 0x0600066F RID: 1647 RVA: 0x0001EEEC File Offset: 0x0001D0EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113346, XrefRangeEnd = 1113391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioAsset._Caption_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000670 RID: 1648 RVA: 0x0001EF34 File Offset: 0x0001D134
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113391, XrefRangeEnd = 1113397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioAsset._Caption_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000671 RID: 1649 RVA: 0x0001EF94 File Offset: 0x0001D194
			// Note: this type is marked as 'beforefieldinit'.
			static _Caption_d__3()
			{
				Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, "<Caption>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr);
				AudioAsset._Caption_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr, "<>1__state");
				AudioAsset._Caption_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr, "<>t__builder");
				AudioAsset._Caption_d__3.NativeFieldInfoPtr_field_Public_AudioAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr, "<>4__this");
				AudioAsset._Caption_d__3.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr, "<stream>5__2");
				AudioAsset._Caption_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr, "<>u__1");
				AudioAsset._Caption_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr, 100663925);
				AudioAsset._Caption_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr, 100663926);
			}

			// Token: 0x06000672 RID: 1650 RVA: 0x000033EF File Offset: 0x000015EF
			public _Caption_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000673 RID: 1651 RVA: 0x0001F04B File Offset: 0x0001D24B
			public _Caption_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioAsset._Caption_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001F060 File Offset: 0x0001D260
			// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001F088 File Offset: 0x0001D288
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001DC RID: 476
			// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001F0AC File Offset: 0x0001D2AC
			// (set) Token: 0x06000677 RID: 1655 RVA: 0x0001F0E0 File Offset: 0x0001D2E0
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DD RID: 477
			// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001F108 File Offset: 0x0001D308
			// (set) Token: 0x06000679 RID: 1657 RVA: 0x0001F13C File Offset: 0x0001D33C
			public unsafe AudioAsset field_Public_AudioAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr_field_Public_AudioAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr_field_Public_AudioAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DE RID: 478
			// (get) Token: 0x0600067A RID: 1658 RVA: 0x0001F164 File Offset: 0x0001D364
			// (set) Token: 0x0600067B RID: 1659 RVA: 0x0001F198 File Offset: 0x0001D398
			public unsafe Stream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DF RID: 479
			// (get) Token: 0x0600067C RID: 1660 RVA: 0x0001F1C0 File Offset: 0x0001D3C0
			// (set) Token: 0x0600067D RID: 1661 RVA: 0x0001F1F4 File Offset: 0x0001D3F4
			public unsafe TaskAwaiter<Prediction> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Prediction>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._Caption_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400049C RID: 1180
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400049D RID: 1181
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400049E RID: 1182
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AudioAsset_0;

			// Token: 0x0400049F RID: 1183
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x040004A0 RID: 1184
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004A1 RID: 1185
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004A2 RID: 1186
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000089 RID: 137
		[ObfuscatedName("VideoKit.Assets.AudioAsset/<ToValue>d__4")]
		public sealed class _ToValue_d__4 : ValueType
		{
			// Token: 0x0600067E RID: 1662 RVA: 0x0001F21C File Offset: 0x0001D41C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113397, XrefRangeEnd = 1113431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioAsset._ToValue_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600067F RID: 1663 RVA: 0x0001F264 File Offset: 0x0001D464
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113431, XrefRangeEnd = 1113437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioAsset._ToValue_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000680 RID: 1664 RVA: 0x0001F2C4 File Offset: 0x0001D4C4
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__4()
			{
				Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioAsset>.NativeClassPtr, "<ToValue>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr);
				AudioAsset._ToValue_d__4.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, "<>1__state");
				AudioAsset._ToValue_d__4.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, "<>t__builder");
				AudioAsset._ToValue_d__4.NativeFieldInfoPtr_field_Public_AudioAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, "<>4__this");
				AudioAsset._ToValue_d__4.NativeFieldInfoPtr_minUploadSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, "minUploadSize");
				AudioAsset._ToValue_d__4.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, "<stream>5__2");
				AudioAsset._ToValue_d__4.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, "<>u__1");
				AudioAsset._ToValue_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, 100663927);
				AudioAsset._ToValue_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr, 100663928);
			}

			// Token: 0x06000681 RID: 1665 RVA: 0x000033EF File Offset: 0x000015EF
			public _ToValue_d__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000682 RID: 1666 RVA: 0x0001F38F File Offset: 0x0001D58F
			public _ToValue_d__4()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioAsset._ToValue_d__4>.NativeClassPtr))
			{
			}

			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001F3A4 File Offset: 0x0001D5A4
			// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001F3CC File Offset: 0x0001D5CC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001F3F0 File Offset: 0x0001D5F0
			// (set) Token: 0x06000686 RID: 1670 RVA: 0x0001F424 File Offset: 0x0001D624
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x06000687 RID: 1671 RVA: 0x0001F44C File Offset: 0x0001D64C
			// (set) Token: 0x06000688 RID: 1672 RVA: 0x0001F480 File Offset: 0x0001D680
			public unsafe AudioAsset field_Public_AudioAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr_field_Public_AudioAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr_field_Public_AudioAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x06000689 RID: 1673 RVA: 0x0001F4A8 File Offset: 0x0001D6A8
			// (set) Token: 0x0600068A RID: 1674 RVA: 0x0001F4D0 File Offset: 0x0001D6D0
			public unsafe int minUploadSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr_minUploadSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr_minUploadSize)) = value;
				}
			}

			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x0600068B RID: 1675 RVA: 0x0001F4F4 File Offset: 0x0001D6F4
			// (set) Token: 0x0600068C RID: 1676 RVA: 0x0001F528 File Offset: 0x0001D728
			public unsafe Stream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x0600068D RID: 1677 RVA: 0x0001F550 File Offset: 0x0001D750
			// (set) Token: 0x0600068E RID: 1678 RVA: 0x0001F584 File Offset: 0x0001D784
			public unsafe TaskAwaiter<Value> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioAsset._ToValue_d__4.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004A3 RID: 1187
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004A4 RID: 1188
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004A5 RID: 1189
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AudioAsset_0;

			// Token: 0x040004A6 RID: 1190
			private static readonly IntPtr NativeFieldInfoPtr_minUploadSize;

			// Token: 0x040004A7 RID: 1191
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x040004A8 RID: 1192
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004A9 RID: 1193
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004AA RID: 1194
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
