using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;

namespace VideoKit.Devices.Outputs
{
	// Token: 0x02000068 RID: 104
	public sealed class TextureOutput : CameraOutput
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x000182A0 File Offset: 0x000164A0
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x000182F0 File Offset: 0x000164F0
		public unsafe ScreenOrientation orientation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_get_orientation_Public_get_ScreenOrientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_set_orientation_Public_set_Void_ScreenOrientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00018344 File Offset: 0x00016544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112369, XrefRangeEnd = 1112374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnFrame(Action<TextureOutput> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_add_OnFrame_Public_add_Void_Action_1_TextureOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000183A0 File Offset: 0x000165A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112374, XrefRangeEnd = 1112379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnFrame(Action<TextureOutput> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_remove_OnFrame_Public_rem_Void_Action_1_TextureOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000183FC File Offset: 0x000165FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1112431, RefRangeEnd = 1112432, XrefRangeStart = 1112379, XrefRangeEnd = 1112431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureOutput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00018448 File Offset: 0x00016648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112432, XrefRangeEnd = 1112433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update(CameraImage image)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x000184A8 File Offset: 0x000166A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1112438, RefRangeEnd = 1112439, XrefRangeStart = 1112433, XrefRangeEnd = 1112438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(CameraImage image, TextureOutput.ConversionOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00018520 File Offset: 0x00016720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112439, XrefRangeEnd = 1112440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Texture2D> NextFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_NextFrame_Public_Task_1_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Texture2D>>(intPtr3) : null;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00018578 File Offset: 0x00016778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112440, XrefRangeEnd = 1112451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000185BC File Offset: 0x000167BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112451, XrefRangeEnd = 1112471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPixelBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.NativeMethodInfoPtr_OnPixelBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00018600 File Offset: 0x00016800
		// Note: this type is marked as 'beforefieldinit'.
		static TextureOutput()
		{
			Il2CppClassPointerStore<TextureOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices.Outputs", "TextureOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr);
			TextureOutput.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, "texture");
			TextureOutput.NativeFieldInfoPtr_OnFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, "OnFrame");
			TextureOutput.NativeFieldInfoPtr_pixelBufferOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, "pixelBufferOutput");
			TextureOutput.NativeFieldInfoPtr_taskCompletionSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, "taskCompletionSource");
			TextureOutput.NativeFieldInfoPtr_fence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, "fence");
			TextureOutput.NativeMethodInfoPtr_get_orientation_Public_get_ScreenOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663786);
			TextureOutput.NativeMethodInfoPtr_set_orientation_Public_set_Void_ScreenOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663787);
			TextureOutput.NativeMethodInfoPtr_add_OnFrame_Public_add_Void_Action_1_TextureOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663788);
			TextureOutput.NativeMethodInfoPtr_remove_OnFrame_Public_rem_Void_Action_1_TextureOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663789);
			TextureOutput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663790);
			TextureOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663791);
			TextureOutput.NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663792);
			TextureOutput.NativeMethodInfoPtr_NextFrame_Public_Task_1_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663793);
			TextureOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663794);
			TextureOutput.NativeMethodInfoPtr_OnPixelBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, 100663795);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00016F18 File Offset: 0x00015118
		public TextureOutput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0001875C File Offset: 0x0001695C
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x00018790 File Offset: 0x00016990
		public unsafe Texture2D texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x000187B8 File Offset: 0x000169B8
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x000187EC File Offset: 0x000169EC
		public unsafe Action<TextureOutput> OnFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_OnFrame);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TextureOutput>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_OnFrame), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x00018814 File Offset: 0x00016A14
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x00018848 File Offset: 0x00016A48
		public unsafe PixelBufferOutput pixelBufferOutput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_pixelBufferOutput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PixelBufferOutput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_pixelBufferOutput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00018870 File Offset: 0x00016A70
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x000188A4 File Offset: 0x00016AA4
		public unsafe TaskCompletionSource<Texture2D> taskCompletionSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_taskCompletionSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<Texture2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_taskCompletionSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x000188CC File Offset: 0x00016ACC
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00018900 File Offset: 0x00016B00
		public unsafe global::Il2CppSystem.Object fence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_fence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureOutput.NativeFieldInfoPtr_fence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeFieldInfoPtr_texture;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeFieldInfoPtr_OnFrame;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeFieldInfoPtr_pixelBufferOutput;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeFieldInfoPtr_taskCompletionSource;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeFieldInfoPtr_fence;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_get_orientation_Public_get_ScreenOrientation_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_set_orientation_Public_set_Void_ScreenOrientation_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_add_OnFrame_Public_add_Void_Action_1_TextureOutput_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnFrame_Public_rem_Void_Action_1_TextureOutput_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_NextFrame_Public_Task_1_Texture2D_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_OnPixelBuffer_Private_Void_0;

		// Token: 0x02000069 RID: 105
		public class ConversionOptions : PixelBufferOutput.ConversionOptions
		{
			// Token: 0x060004F3 RID: 1267 RVA: 0x00018928 File Offset: 0x00016B28
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConversionOptions()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureOutput.ConversionOptions>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureOutput.ConversionOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004F4 RID: 1268 RVA: 0x00018973 File Offset: 0x00016B73
			// Note: this type is marked as 'beforefieldinit'.
			static ConversionOptions()
			{
				Il2CppClassPointerStore<TextureOutput.ConversionOptions>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextureOutput>.NativeClassPtr, "ConversionOptions");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureOutput.ConversionOptions>.NativeClassPtr);
				TextureOutput.ConversionOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureOutput.ConversionOptions>.NativeClassPtr, 100663796);
			}

			// Token: 0x060004F5 RID: 1269 RVA: 0x000180AB File Offset: 0x000162AB
			public ConversionOptions(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040003C2 RID: 962
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
