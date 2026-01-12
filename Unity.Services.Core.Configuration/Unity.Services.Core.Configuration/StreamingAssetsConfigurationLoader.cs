using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using Unity.Services.Core.Internal.Serialization;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x0200000B RID: 11
	public class StreamingAssetsConfigurationLoader : Object
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00003170 File Offset: 0x00001370
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamingAssetsConfigurationLoader(IJsonSerializer serializer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingAssetsConfigurationLoader.NativeMethodInfoPtr__ctor_Public_Void_IJsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000031D4 File Offset: 0x000013D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184409, XrefRangeEnd = 1184423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<SerializableProjectConfiguration> GetConfigAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingAssetsConfigurationLoader.NativeMethodInfoPtr_GetConfigAsync_Public_Virtual_Final_New_Task_1_SerializableProjectConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<SerializableProjectConfiguration>>(intPtr3) : null;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000322C File Offset: 0x0000142C
		// Note: this type is marked as 'beforefieldinit'.
		static StreamingAssetsConfigurationLoader()
		{
			Il2CppClassPointerStore<StreamingAssetsConfigurationLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "StreamingAssetsConfigurationLoader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader>.NativeClassPtr);
			StreamingAssetsConfigurationLoader.NativeFieldInfoPtr_m_Serializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader>.NativeClassPtr, "m_Serializer");
			StreamingAssetsConfigurationLoader.NativeMethodInfoPtr__ctor_Public_Void_IJsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader>.NativeClassPtr, 100663324);
			StreamingAssetsConfigurationLoader.NativeMethodInfoPtr_GetConfigAsync_Public_Virtual_Final_New_Task_1_SerializableProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader>.NativeClassPtr, 100663325);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002140 File Offset: 0x00000340
		public StreamingAssetsConfigurationLoader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003298 File Offset: 0x00001498
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000032CC File Offset: 0x000014CC
		public unsafe IJsonSerializer m_Serializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader.NativeFieldInfoPtr_m_Serializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IJsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader.NativeFieldInfoPtr_m_Serializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr_m_Serializer;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IJsonSerializer_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_GetConfigAsync_Public_Virtual_Final_New_Task_1_SerializableProjectConfiguration_0;

		// Token: 0x0200000C RID: 12
		[ObfuscatedName("Unity.Services.Core.Configuration.StreamingAssetsConfigurationLoader/<GetConfigAsync>d__2")]
		public sealed class _GetConfigAsync_d__2 : ValueType
		{
			// Token: 0x06000049 RID: 73 RVA: 0x000032F4 File Offset: 0x000014F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184379, XrefRangeEnd = 1184403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600004A RID: 74 RVA: 0x0000333C File Offset: 0x0000153C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184403, XrefRangeEnd = 1184409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600004B RID: 75 RVA: 0x0000339C File Offset: 0x0000159C
			// Note: this type is marked as 'beforefieldinit'.
			static _GetConfigAsync_d__2()
			{
				Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader>.NativeClassPtr, "<GetConfigAsync>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr);
				StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr, "<>1__state");
				StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr, "<>t__builder");
				StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr_field_Public_StreamingAssetsConfigurationLoader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr, "<>4__this");
				StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr, "<>u__1");
				StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr, 100663326);
				StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr, 100663327);
			}

			// Token: 0x0600004C RID: 76 RVA: 0x0000309C File Offset: 0x0000129C
			public _GetConfigAsync_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600004D RID: 77 RVA: 0x0000343F File Offset: 0x0000163F
			public _GetConfigAsync_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamingAssetsConfigurationLoader._GetConfigAsync_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600004E RID: 78 RVA: 0x00003454 File Offset: 0x00001654
			// (set) Token: 0x0600004F RID: 79 RVA: 0x0000347C File Offset: 0x0000167C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x06000050 RID: 80 RVA: 0x000034A0 File Offset: 0x000016A0
			// (set) Token: 0x06000051 RID: 81 RVA: 0x000034D4 File Offset: 0x000016D4
			public unsafe AsyncTaskMethodBuilder<SerializableProjectConfiguration> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<SerializableProjectConfiguration>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000052 RID: 82 RVA: 0x000034FC File Offset: 0x000016FC
			// (set) Token: 0x06000053 RID: 83 RVA: 0x00003530 File Offset: 0x00001730
			public unsafe StreamingAssetsConfigurationLoader field_Public_StreamingAssetsConfigurationLoader_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr_field_Public_StreamingAssetsConfigurationLoader_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamingAssetsConfigurationLoader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr_field_Public_StreamingAssetsConfigurationLoader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000054 RID: 84 RVA: 0x00003558 File Offset: 0x00001758
			// (set) Token: 0x06000055 RID: 85 RVA: 0x0000358C File Offset: 0x0000178C
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingAssetsConfigurationLoader._GetConfigAsync_d__2.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000029 RID: 41
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StreamingAssetsConfigurationLoader_0;

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
