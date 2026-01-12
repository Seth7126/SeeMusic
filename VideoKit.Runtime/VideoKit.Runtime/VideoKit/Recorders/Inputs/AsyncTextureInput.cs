using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Rendering;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x0200006A RID: 106
	public sealed class AsyncTextureInput : TextureInput
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x000189A8 File Offset: 0x00016BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112477, XrefRangeEnd = 1112481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncTextureInput(MediaRecorder recorder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00018A0C File Offset: 0x00016C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112481, XrefRangeEnd = 1112501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CommitFrame(Texture texture, long timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00018A78 File Offset: 0x00016C78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112501, XrefRangeEnd = 1112502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00018ABC File Offset: 0x00016CBC
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncTextureInput()
		{
			Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "AsyncTextureInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr);
			AsyncTextureInput.NativeFieldInfoPtr_commit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr, "commit");
			AsyncTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr, 100663797);
			AsyncTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr, 100663798);
			AsyncTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr, 100663799);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00018B3C File Offset: 0x00016D3C
		public AsyncTextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00018B48 File Offset: 0x00016D48
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00018B70 File Offset: 0x00016D70
		public unsafe bool commit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncTextureInput.NativeFieldInfoPtr_commit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncTextureInput.NativeFieldInfoPtr_commit)) = value;
			}
		}

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeFieldInfoPtr_commit;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x0200006B RID: 107
		[ObfuscatedName("VideoKit.Recorders.Inputs.AsyncTextureInput/<>c__DisplayClass1_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAsIntiUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060004FD RID: 1277 RVA: 0x00018B94 File Offset: 0x00016D94
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAsIntiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004FE RID: 1278 RVA: 0x00018BE0 File Offset: 0x00016DE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112471, XrefRangeEnd = 1112477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CommitFrame_b__0(AsyncGPUReadbackRequest request)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref request;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeMethodInfoPtr__CommitFrame_b__0_Internal_Void_AsyncGPUReadbackRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060004FF RID: 1279 RVA: 0x00018C34 File Offset: 0x00016E34
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAsIntiUnique()
			{
				Il2CppClassPointerStore<AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncTextureInput>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique>.NativeClassPtr);
				AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeFieldInfoPtr_field_Public_AsyncTextureInput_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique>.NativeClassPtr, "<>4__this");
				AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeFieldInfoPtr_timestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique>.NativeClassPtr, "timestamp");
				AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique>.NativeClassPtr, 100663800);
				AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeMethodInfoPtr__CommitFrame_b__0_Internal_Void_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique>.NativeClassPtr, 100663801);
			}

			// Token: 0x06000500 RID: 1280 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedAsIntiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x06000501 RID: 1281 RVA: 0x00018CB0 File Offset: 0x00016EB0
			// (set) Token: 0x06000502 RID: 1282 RVA: 0x00018CE4 File Offset: 0x00016EE4
			public unsafe AsyncTextureInput field_Public_AsyncTextureInput_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeFieldInfoPtr_field_Public_AsyncTextureInput_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTextureInput>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeFieldInfoPtr_field_Public_AsyncTextureInput_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000172 RID: 370
			// (get) Token: 0x06000503 RID: 1283 RVA: 0x00018D0C File Offset: 0x00016F0C
			// (set) Token: 0x06000504 RID: 1284 RVA: 0x00018D34 File Offset: 0x00016F34
			public unsafe long timestamp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeFieldInfoPtr_timestamp);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncTextureInput.ObjectCompilerGeneratedNPrivateSealedAsIntiUnique.NativeFieldInfoPtr_timestamp)) = value;
				}
			}

			// Token: 0x040003C7 RID: 967
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AsyncTextureInput_0;

			// Token: 0x040003C8 RID: 968
			private static readonly IntPtr NativeFieldInfoPtr_timestamp;

			// Token: 0x040003C9 RID: 969
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003CA RID: 970
			private static readonly IntPtr NativeMethodInfoPtr__CommitFrame_b__0_Internal_Void_AsyncGPUReadbackRequest_0;
		}
	}
}
