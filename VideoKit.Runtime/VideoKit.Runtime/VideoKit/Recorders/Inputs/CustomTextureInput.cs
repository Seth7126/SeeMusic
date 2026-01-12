using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using VideoKit.Recorders.Clocks;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x02000077 RID: 119
	public sealed class CustomTextureInput : global::Il2CppSystem.Object
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0001BCB4 File Offset: 0x00019EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112937, XrefRangeEnd = 1112942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomTextureInput(MediaRecorder recorder, IClock clock, Texture texture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001BD48 File Offset: 0x00019F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112942, XrefRangeEnd = 1112947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomTextureInput(MediaRecorder recorder, Texture texture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001BDC4 File Offset: 0x00019FC4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1112968, RefRangeEnd = 1112972, XrefRangeStart = 1112947, XrefRangeEnd = 1112968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomTextureInput(TextureInput input, IClock clock, Texture texture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001BE58 File Offset: 0x0001A058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112972, XrefRangeEnd = 1112973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomTextureInput(TextureInput input, Texture texture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001BED4 File Offset: 0x0001A0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112973, XrefRangeEnd = 1112979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001BF18 File Offset: 0x0001A118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112979, XrefRangeEnd = 1112984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CommitFrames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput.NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001BF70 File Offset: 0x0001A170
		// Note: this type is marked as 'beforefieldinit'.
		static CustomTextureInput()
		{
			Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "CustomTextureInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr);
			CustomTextureInput.NativeFieldInfoPtr_frameSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "frameSkip");
			CustomTextureInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "input");
			CustomTextureInput.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "clock");
			CustomTextureInput.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "texture");
			CustomTextureInput.NativeFieldInfoPtr_attachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "attachment");
			CustomTextureInput.NativeFieldInfoPtr_frameIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "frameIdx");
			CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, 100663858);
			CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, 100663859);
			CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, 100663860);
			CustomTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, 100663861);
			CustomTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, 100663862);
			CustomTextureInput.NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, 100663863);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000030C0 File Offset: 0x000012C0
		public CustomTextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0001C090 File Offset: 0x0001A290
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x0001C0B8 File Offset: 0x0001A2B8
		public unsafe int frameSkip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_frameSkip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_frameSkip)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0001C0DC File Offset: 0x0001A2DC
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0001C110 File Offset: 0x0001A310
		public unsafe TextureInput input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0001C138 File Offset: 0x0001A338
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x0001C16C File Offset: 0x0001A36C
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001C194 File Offset: 0x0001A394
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0001C1C8 File Offset: 0x0001A3C8
		public unsafe Texture texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0001C1F0 File Offset: 0x0001A3F0
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x0001C224 File Offset: 0x0001A424
		public unsafe CustomTextureInput.CustomTextureInputAttachment attachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_attachment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomTextureInput.CustomTextureInputAttachment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_attachment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0001C24C File Offset: 0x0001A44C
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x0001C274 File Offset: 0x0001A474
		public unsafe int frameIdx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_frameIdx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput.NativeFieldInfoPtr_frameIdx)) = value;
			}
		}

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeFieldInfoPtr_frameSkip;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeFieldInfoPtr_texture;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeFieldInfoPtr_attachment;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeFieldInfoPtr_frameIdx;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_Texture_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Texture_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_Texture_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_Texture_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0;

		// Token: 0x02000078 RID: 120
		public sealed class CustomTextureInputAttachment : MonoBehaviour
		{
			// Token: 0x060005C2 RID: 1474 RVA: 0x0001C298 File Offset: 0x0001A498
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CustomTextureInputAttachment()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomTextureInput.CustomTextureInputAttachment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput.CustomTextureInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C3 RID: 1475 RVA: 0x0001C2E3 File Offset: 0x0001A4E3
			// Note: this type is marked as 'beforefieldinit'.
			static CustomTextureInputAttachment()
			{
				Il2CppClassPointerStore<CustomTextureInput.CustomTextureInputAttachment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "CustomTextureInputAttachment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomTextureInput.CustomTextureInputAttachment>.NativeClassPtr);
				CustomTextureInput.CustomTextureInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput.CustomTextureInputAttachment>.NativeClassPtr, 100663864);
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x00005DA7 File Offset: 0x00003FA7
			public CustomTextureInputAttachment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400043A RID: 1082
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000079 RID: 121
		[ObfuscatedName("VideoKit.Recorders.Inputs.CustomTextureInput/<CommitFrames>d__11")]
		public sealed class _CommitFrames_d__11 : global::Il2CppSystem.Object
		{
			// Token: 0x060005C5 RID: 1477 RVA: 0x0001C318 File Offset: 0x0001A518
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CommitFrames_d__11(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005C6 RID: 1478 RVA: 0x0001C378 File Offset: 0x0001A578
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C7 RID: 1479 RVA: 0x0001C3BC File Offset: 0x0001A5BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112921, XrefRangeEnd = 1112931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170001AC RID: 428
			// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001C40C File Offset: 0x0001A60C
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005C9 RID: 1481 RVA: 0x0001C464 File Offset: 0x0001A664
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112931, XrefRangeEnd = 1112937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170001AD RID: 429
			// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001C4A8 File Offset: 0x0001A6A8
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005CB RID: 1483 RVA: 0x0001C500 File Offset: 0x0001A700
			// Note: this type is marked as 'beforefieldinit'.
			static _CommitFrames_d__11()
			{
				Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CustomTextureInput>.NativeClassPtr, "<CommitFrames>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr);
				CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, "<>1__state");
				CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, "<>2__current");
				CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Public_CustomTextureInput_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, "<>4__this");
				CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr__yielder_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, "<yielder>5__2");
				CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, 100663865);
				CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, 100663866);
				CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, 100663867);
				CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, 100663868);
				CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, 100663869);
				CustomTextureInput._CommitFrames_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomTextureInput._CommitFrames_d__11>.NativeClassPtr, 100663870);
			}

			// Token: 0x060005CC RID: 1484 RVA: 0x000030C0 File Offset: 0x000012C0
			public _CommitFrames_d__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A8 RID: 424
			// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001C5F4 File Offset: 0x0001A7F4
			// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001C61C File Offset: 0x0001A81C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001C640 File Offset: 0x0001A840
			// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0001C674 File Offset: 0x0001A874
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AA RID: 426
			// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001C69C File Offset: 0x0001A89C
			// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001C6D0 File Offset: 0x0001A8D0
			public unsafe CustomTextureInput field_Public_CustomTextureInput_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Public_CustomTextureInput_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomTextureInput>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr_field_Public_CustomTextureInput_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AB RID: 427
			// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001C6F8 File Offset: 0x0001A8F8
			// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001C72C File Offset: 0x0001A92C
			public unsafe WaitForEndOfFrame _yielder_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr__yielder_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitForEndOfFrame>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomTextureInput._CommitFrames_d__11.NativeFieldInfoPtr__yielder_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400043B RID: 1083
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400043C RID: 1084
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400043D RID: 1085
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CustomTextureInput_0;

			// Token: 0x0400043E RID: 1086
			private static readonly IntPtr NativeFieldInfoPtr__yielder_5__2;

			// Token: 0x0400043F RID: 1087
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000440 RID: 1088
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000441 RID: 1089
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000442 RID: 1090
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000443 RID: 1091
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000444 RID: 1092
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
