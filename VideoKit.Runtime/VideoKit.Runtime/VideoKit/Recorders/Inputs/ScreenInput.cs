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
	// Token: 0x0200007F RID: 127
	public sealed class ScreenInput : global::Il2CppSystem.Object
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x0001D450 File Offset: 0x0001B650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113179, XrefRangeEnd = 1113184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenInput(MediaRecorder recorder, IClock clock = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001D4CC File Offset: 0x0001B6CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1113204, RefRangeEnd = 1113206, XrefRangeStart = 1113184, XrefRangeEnd = 1113204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenInput(TextureInput input, IClock clock = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001D548 File Offset: 0x0001B748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113206, XrefRangeEnd = 1113212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001D58C File Offset: 0x0001B78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113212, XrefRangeEnd = 1113217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CommitFrames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput.NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001D5E4 File Offset: 0x0001B7E4
		// Note: this type is marked as 'beforefieldinit'.
		static ScreenInput()
		{
			Il2CppClassPointerStore<ScreenInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "ScreenInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr);
			ScreenInput.NativeFieldInfoPtr_frameSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "frameSkip");
			ScreenInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "input");
			ScreenInput.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "clock");
			ScreenInput.NativeFieldInfoPtr_descriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "descriptor");
			ScreenInput.NativeFieldInfoPtr_attachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "attachment");
			ScreenInput.NativeFieldInfoPtr_frameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "frameCount");
			ScreenInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, 100663889);
			ScreenInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, 100663890);
			ScreenInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, 100663891);
			ScreenInput.NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, 100663892);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000030C0 File Offset: 0x000012C0
		public ScreenInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0001D6DC File Offset: 0x0001B8DC
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x0001D704 File Offset: 0x0001B904
		public unsafe int frameSkip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_frameSkip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_frameSkip)) = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001D728 File Offset: 0x0001B928
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0001D75C File Offset: 0x0001B95C
		public unsafe TextureInput input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0001D784 File Offset: 0x0001B984
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x0001D7B8 File Offset: 0x0001B9B8
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0001D7E0 File Offset: 0x0001B9E0
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x0001D808 File Offset: 0x0001BA08
		public unsafe RenderTextureDescriptor descriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_descriptor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_descriptor)) = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0001D82C File Offset: 0x0001BA2C
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0001D860 File Offset: 0x0001BA60
		public unsafe ScreenInput.ScreenInputAttachment attachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_attachment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenInput.ScreenInputAttachment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_attachment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0001D888 File Offset: 0x0001BA88
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0001D8B0 File Offset: 0x0001BAB0
		public unsafe int frameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_frameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput.NativeFieldInfoPtr_frameCount)) = value;
			}
		}

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeFieldInfoPtr_frameSkip;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeFieldInfoPtr_descriptor;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeFieldInfoPtr_attachment;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeFieldInfoPtr_frameCount;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_0;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_0;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0;

		// Token: 0x02000080 RID: 128
		public sealed class ScreenInputAttachment : MonoBehaviour
		{
			// Token: 0x0600061A RID: 1562 RVA: 0x0001D8D4 File Offset: 0x0001BAD4
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScreenInputAttachment()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenInput.ScreenInputAttachment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput.ScreenInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600061B RID: 1563 RVA: 0x0001D91F File Offset: 0x0001BB1F
			// Note: this type is marked as 'beforefieldinit'.
			static ScreenInputAttachment()
			{
				Il2CppClassPointerStore<ScreenInput.ScreenInputAttachment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "ScreenInputAttachment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenInput.ScreenInputAttachment>.NativeClassPtr);
				ScreenInput.ScreenInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput.ScreenInputAttachment>.NativeClassPtr, 100663893);
			}

			// Token: 0x0600061C RID: 1564 RVA: 0x00005DA7 File Offset: 0x00003FA7
			public ScreenInputAttachment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400046A RID: 1130
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000081 RID: 129
		[ObfuscatedName("VideoKit.Recorders.Inputs.ScreenInput/<CommitFrames>d__9")]
		public sealed class _CommitFrames_d__9 : global::Il2CppSystem.Object
		{
			// Token: 0x0600061D RID: 1565 RVA: 0x0001D954 File Offset: 0x0001BB54
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CommitFrames_d__9(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600061E RID: 1566 RVA: 0x0001D9B4 File Offset: 0x0001BBB4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600061F RID: 1567 RVA: 0x0001D9F8 File Offset: 0x0001BBF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113148, XrefRangeEnd = 1113173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001DA48 File Offset: 0x0001BC48
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000621 RID: 1569 RVA: 0x0001DAA0 File Offset: 0x0001BCA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113173, XrefRangeEnd = 1113179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000623 RID: 1571 RVA: 0x0001DB3C File Offset: 0x0001BD3C
			// Note: this type is marked as 'beforefieldinit'.
			static _CommitFrames_d__9()
			{
				Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScreenInput>.NativeClassPtr, "<CommitFrames>d__9");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr);
				ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, "<>1__state");
				ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, "<>2__current");
				ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Public_ScreenInput_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, "<>4__this");
				ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr__yielder_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, "<yielder>5__2");
				ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, 100663894);
				ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, 100663895);
				ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, 100663896);
				ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, 100663897);
				ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, 100663898);
				ScreenInput._CommitFrames_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenInput._CommitFrames_d__9>.NativeClassPtr, 100663899);
			}

			// Token: 0x06000624 RID: 1572 RVA: 0x000030C0 File Offset: 0x000012C0
			public _CommitFrames_d__9(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001BE RID: 446
			// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001DC30 File Offset: 0x0001BE30
			// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001DC58 File Offset: 0x0001BE58
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170001BF RID: 447
			// (get) Token: 0x06000627 RID: 1575 RVA: 0x0001DC7C File Offset: 0x0001BE7C
			// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001DCB0 File Offset: 0x0001BEB0
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001DCD8 File Offset: 0x0001BED8
			// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001DD0C File Offset: 0x0001BF0C
			public unsafe ScreenInput field_Public_ScreenInput_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Public_ScreenInput_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenInput>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr_field_Public_ScreenInput_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001DD34 File Offset: 0x0001BF34
			// (set) Token: 0x0600062C RID: 1580 RVA: 0x0001DD68 File Offset: 0x0001BF68
			public unsafe WaitForEndOfFrame _yielder_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr__yielder_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitForEndOfFrame>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenInput._CommitFrames_d__9.NativeFieldInfoPtr__yielder_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400046B RID: 1131
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400046C RID: 1132
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400046D RID: 1133
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ScreenInput_0;

			// Token: 0x0400046E RID: 1134
			private static readonly IntPtr NativeFieldInfoPtr__yielder_5__2;

			// Token: 0x0400046F RID: 1135
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000470 RID: 1136
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000471 RID: 1137
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000472 RID: 1138
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000473 RID: 1139
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000474 RID: 1140
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
