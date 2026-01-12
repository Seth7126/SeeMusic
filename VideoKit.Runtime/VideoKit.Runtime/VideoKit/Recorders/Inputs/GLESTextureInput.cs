using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x0200007A RID: 122
	public sealed class GLESTextureInput : TextureInput
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x0001C754 File Offset: 0x0001A954
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1113032, RefRangeEnd = 1113033, XrefRangeStart = 1113005, XrefRangeEnd = 1113032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GLESTextureInput(MediaRecorder recorder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001C7B8 File Offset: 0x0001A9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113033, XrefRangeEnd = 1113080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001C824 File Offset: 0x0001AA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113080, XrefRangeEnd = 1113090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001C868 File Offset: 0x0001AA68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113090, XrefRangeEnd = 1113096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RunOnRenderThread(CommandBuffer commandBuffer, Action action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.NativeMethodInfoPtr_RunOnRenderThread_Private_Static_Void_CommandBuffer_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001C8CC File Offset: 0x0001AACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113096, XrefRangeEnd = 1113106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnRenderThreadInvoke(int _, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref _;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.NativeMethodInfoPtr_OnRenderThreadInvoke_Private_Static_Void_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001C924 File Offset: 0x0001AB24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113106, XrefRangeEnd = 1113117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnReadbackCompleted(IntPtr context, IntPtr pixelBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.NativeMethodInfoPtr_OnReadbackCompleted_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001C97C File Offset: 0x0001AB7C
		// Note: this type is marked as 'beforefieldinit'.
		static GLESTextureInput()
		{
			Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "GLESTextureInput");
			GLESTextureInput.NativeFieldInfoPtr_frameBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, "frameBuffer");
			GLESTextureInput.NativeFieldInfoPtr_frameBufferID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, "frameBufferID");
			GLESTextureInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, "input");
			GLESTextureInput.NativeFieldInfoPtr_fence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, "fence");
			GLESTextureInput.NativeFieldInfoPtr_RenderThreadCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, "RenderThreadCallback");
			GLESTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, 100663871);
			GLESTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, 100663872);
			GLESTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, 100663873);
			GLESTextureInput.NativeMethodInfoPtr_RunOnRenderThread_Private_Static_Void_CommandBuffer_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, 100663875);
			GLESTextureInput.NativeMethodInfoPtr_OnRenderThreadInvoke_Private_Static_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, 100663876);
			GLESTextureInput.NativeMethodInfoPtr_OnReadbackCompleted_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, 100663877);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00018B3C File Offset: 0x00016D3C
		public GLESTextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001CA80 File Offset: 0x0001AC80
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001CAB4 File Offset: 0x0001ACB4
		public unsafe RenderTexture frameBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_frameBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_frameBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0001CADC File Offset: 0x0001ACDC
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0001CB04 File Offset: 0x0001AD04
		public unsafe IntPtr frameBufferID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_frameBufferID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_frameBufferID)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0001CB28 File Offset: 0x0001AD28
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0001CB50 File Offset: 0x0001AD50
		public unsafe IntPtr input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_input);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_input)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0001CB74 File Offset: 0x0001AD74
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0001CBA8 File Offset: 0x0001ADA8
		public unsafe global::Il2CppSystem.Object fence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_fence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.NativeFieldInfoPtr_fence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x0001CBEE File Offset: 0x0001ADEE
		public unsafe static IntPtr RenderThreadCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GLESTextureInput.NativeFieldInfoPtr_RenderThreadCallback, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GLESTextureInput.NativeFieldInfoPtr_RenderThreadCallback, (void*)(&value));
			}
		}

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeFieldInfoPtr_frameBuffer;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeFieldInfoPtr_frameBufferID;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeFieldInfoPtr_fence;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeFieldInfoPtr_RenderThreadCallback;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_RunOnRenderThread_Private_Static_Void_CommandBuffer_Action_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_OnRenderThreadInvoke_Private_Static_Void_Int32_IntPtr_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_OnReadbackCompleted_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x0200007B RID: 123
		public sealed class UnityRenderingEventAndData : MulticastDelegate
		{
			// Token: 0x060005E7 RID: 1511 RVA: 0x0001CC00 File Offset: 0x0001AE00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112984, XrefRangeEnd = 1112990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnityRenderingEventAndData(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GLESTextureInput.UnityRenderingEventAndData>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E8 RID: 1512 RVA: 0x0001CC78 File Offset: 0x0001AE78
			[CallerCount(0)]
			public unsafe void Invoke(int _, IntPtr data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref _;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E9 RID: 1513 RVA: 0x0001CCE0 File Offset: 0x0001AEE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112990, XrefRangeEnd = 1112997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(int _, IntPtr data, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref _;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060005EA RID: 1514 RVA: 0x0001CD8C File Offset: 0x0001AF8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005EB RID: 1515 RVA: 0x0001CDE8 File Offset: 0x0001AFE8
			// Note: this type is marked as 'beforefieldinit'.
			static UnityRenderingEventAndData()
			{
				Il2CppClassPointerStore<GLESTextureInput.UnityRenderingEventAndData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, "UnityRenderingEventAndData");
				GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput.UnityRenderingEventAndData>.NativeClassPtr, 100663878);
				GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput.UnityRenderingEventAndData>.NativeClassPtr, 100663879);
				GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput.UnityRenderingEventAndData>.NativeClassPtr, 100663880);
				GLESTextureInput.UnityRenderingEventAndData.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput.UnityRenderingEventAndData>.NativeClassPtr, 100663881);
			}

			// Token: 0x060005EC RID: 1516 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public UnityRenderingEventAndData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060005ED RID: 1517 RVA: 0x0001CE59 File Offset: 0x0001B059
			public static implicit operator GLESTextureInput.UnityRenderingEventAndData(Action<int, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<GLESTextureInput.UnityRenderingEventAndData>(A_0);
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x0001CE61 File Offset: 0x0001B061
			public static GLESTextureInput.UnityRenderingEventAndData operator +(GLESTextureInput.UnityRenderingEventAndData A_0, GLESTextureInput.UnityRenderingEventAndData A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<GLESTextureInput.UnityRenderingEventAndData>();
			}

			// Token: 0x060005EF RID: 1519 RVA: 0x0001CE6F File Offset: 0x0001B06F
			public static GLESTextureInput.UnityRenderingEventAndData operator -(GLESTextureInput.UnityRenderingEventAndData A_0, GLESTextureInput.UnityRenderingEventAndData A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<GLESTextureInput.UnityRenderingEventAndData>();
				}
				return delegate2;
			}

			// Token: 0x04000450 RID: 1104
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000451 RID: 1105
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_IntPtr_0;

			// Token: 0x04000452 RID: 1106
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_IntPtr_AsyncCallback_Object_0;

			// Token: 0x04000453 RID: 1107
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200007C RID: 124
		[ObfuscatedName("VideoKit.Recorders.Inputs.GLESTextureInput/<>c__DisplayClass1_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060005F0 RID: 1520 RVA: 0x0001CE80 File Offset: 0x0001B080
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005F1 RID: 1521 RVA: 0x0001CECC File Offset: 0x0001B0CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112997, XrefRangeEnd = 1113000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CommitFrame_b__0(IntPtr pixelBuffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref pixelBuffer;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeMethodInfoPtr__CommitFrame_b__0_Internal_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005F2 RID: 1522 RVA: 0x0001CF20 File Offset: 0x0001B120
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113000, XrefRangeEnd = 1113005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CommitFrame_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeMethodInfoPtr__CommitFrame_b__1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005F3 RID: 1523 RVA: 0x0001CF64 File Offset: 0x0001B164
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique()
			{
				Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GLESTextureInput>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr);
				GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_field_Public_GLESTextureInput_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr, "<>4__this");
				GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_timestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr, "timestamp");
				GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr, "handle");
				GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr, 100663882);
				GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeMethodInfoPtr__CommitFrame_b__0_Internal_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr, 100663883);
				GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeMethodInfoPtr__CommitFrame_b__1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique>.NativeClassPtr, 100663884);
			}

			// Token: 0x060005F4 RID: 1524 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001D008 File Offset: 0x0001B208
			// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001D03C File Offset: 0x0001B23C
			public unsafe GLESTextureInput field_Public_GLESTextureInput_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_field_Public_GLESTextureInput_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GLESTextureInput>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_field_Public_GLESTextureInput_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001D064 File Offset: 0x0001B264
			// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0001D08C File Offset: 0x0001B28C
			public unsafe long timestamp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_timestamp);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_timestamp)) = value;
				}
			}

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001D0B0 File Offset: 0x0001B2B0
			// (set) Token: 0x060005FA RID: 1530 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
			public unsafe GCHandle handle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_handle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GLESTextureInput.ObjectCompilerGeneratedNPrivateSealedGLIntiGChaUnique.NativeFieldInfoPtr_handle)) = value;
				}
			}

			// Token: 0x04000454 RID: 1108
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GLESTextureInput_0;

			// Token: 0x04000455 RID: 1109
			private static readonly IntPtr NativeFieldInfoPtr_timestamp;

			// Token: 0x04000456 RID: 1110
			private static readonly IntPtr NativeFieldInfoPtr_handle;

			// Token: 0x04000457 RID: 1111
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000458 RID: 1112
			private static readonly IntPtr NativeMethodInfoPtr__CommitFrame_b__0_Internal_Void_IntPtr_0;

			// Token: 0x04000459 RID: 1113
			private static readonly IntPtr NativeMethodInfoPtr__CommitFrame_b__1_Internal_Void_0;
		}
	}
}
