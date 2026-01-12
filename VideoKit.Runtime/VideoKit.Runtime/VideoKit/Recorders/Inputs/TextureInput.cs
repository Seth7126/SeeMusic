using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x02000082 RID: 130
	public class TextureInput : global::Il2CppSystem.Object
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001DD90 File Offset: 0x0001BF90
		public unsafe virtual ValueTuple<int, int> frameSize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113217, XrefRangeEnd = 1113219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextureInput.NativeMethodInfoPtr_get_frameSize_Public_Virtual_New_get_ValueTuple_2_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001DDE8 File Offset: 0x0001BFE8
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureInput(MediaRecorder recorder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureInput>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001DE4C File Offset: 0x0001C04C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113219, XrefRangeEnd = 1113247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CommitFrame(Texture texture, long timestamp)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_New_Void_Texture_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001DEC4 File Offset: 0x0001C0C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1113253, RefRangeEnd = 1113255, XrefRangeStart = 1113247, XrefRangeEnd = 1113253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001DF14 File Offset: 0x0001C114
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1113269, RefRangeEnd = 1113279, XrefRangeStart = 1113255, XrefRangeEnd = 1113269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TextureInput CreateDefault(MediaRecorder recorder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureInput.NativeMethodInfoPtr_CreateDefault_Public_Static_TextureInput_MediaRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr3) : null;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001DF74 File Offset: 0x0001C174
		public unsafe static bool AllowGLESDefault
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113279, XrefRangeEnd = 1113281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureInput.NativeMethodInfoPtr_get_AllowGLESDefault_Private_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001DFB8 File Offset: 0x0001C1B8
		// Note: this type is marked as 'beforefieldinit'.
		static TextureInput()
		{
			Il2CppClassPointerStore<TextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "TextureInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureInput>.NativeClassPtr);
			TextureInput.NativeFieldInfoPtr_UseGLESTextureInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, "UseGLESTextureInput");
			TextureInput.NativeFieldInfoPtr_recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, "recorder");
			TextureInput.NativeFieldInfoPtr_readbackBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, "readbackBuffer");
			TextureInput.NativeMethodInfoPtr_get_frameSize_Public_Virtual_New_get_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, 100663900);
			TextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, 100663901);
			TextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_New_Void_Texture_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, 100663902);
			TextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, 100663903);
			TextureInput.NativeMethodInfoPtr_CreateDefault_Public_Static_TextureInput_MediaRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, 100663904);
			TextureInput.NativeMethodInfoPtr_get_AllowGLESDefault_Private_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureInput>.NativeClassPtr, 100663905);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000030C0 File Offset: 0x000012C0
		public TextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001E09C File Offset: 0x0001C29C
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001E0BA File Offset: 0x0001C2BA
		public unsafe static bool UseGLESTextureInput
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TextureInput.NativeFieldInfoPtr_UseGLESTextureInput, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureInput.NativeFieldInfoPtr_UseGLESTextureInput, (void*)(&value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001E0CC File Offset: 0x0001C2CC
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0001E100 File Offset: 0x0001C300
		public unsafe MediaRecorder recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureInput.NativeFieldInfoPtr_recorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureInput.NativeFieldInfoPtr_recorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001E128 File Offset: 0x0001C328
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0001E15C File Offset: 0x0001C35C
		public unsafe Texture2D readbackBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureInput.NativeFieldInfoPtr_readbackBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureInput.NativeFieldInfoPtr_readbackBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeFieldInfoPtr_UseGLESTextureInput;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeFieldInfoPtr_recorder;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeFieldInfoPtr_readbackBuffer;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeMethodInfoPtr_get_frameSize_Public_Virtual_New_get_ValueTuple_2_Int32_Int32_0;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Virtual_New_Void_Texture_Int64_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefault_Public_Static_TextureInput_MediaRecorder_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowGLESDefault_Private_Static_get_Boolean_0;
	}
}
