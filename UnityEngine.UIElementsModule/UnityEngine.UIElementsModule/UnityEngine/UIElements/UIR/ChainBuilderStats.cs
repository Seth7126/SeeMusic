using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000308 RID: 776
	[StructLayout(2)]
	public struct ChainBuilderStats
	{
		// Token: 0x06002890 RID: 10384 RVA: 0x000BF1FC File Offset: 0x000BD3FC
		// Note: this type is marked as 'beforefieldinit'.
		static ChainBuilderStats()
		{
			Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "ChainBuilderStats");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr);
			ChainBuilderStats.NativeFieldInfoPtr_elementsAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "elementsAdded");
			ChainBuilderStats.NativeFieldInfoPtr_elementsRemoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "elementsRemoved");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveClipUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveClipUpdates");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveClipUpdatesExpanded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveClipUpdatesExpanded");
			ChainBuilderStats.NativeFieldInfoPtr_nonRecursiveClipUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "nonRecursiveClipUpdates");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveTransformUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveTransformUpdates");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveTransformUpdatesExpanded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveTransformUpdatesExpanded");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveOpacityUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveOpacityUpdates");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveOpacityUpdatesExpanded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveOpacityUpdatesExpanded");
			ChainBuilderStats.NativeFieldInfoPtr_colorUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "colorUpdates");
			ChainBuilderStats.NativeFieldInfoPtr_colorUpdatesExpanded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "colorUpdatesExpanded");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveVisualUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveVisualUpdates");
			ChainBuilderStats.NativeFieldInfoPtr_recursiveVisualUpdatesExpanded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "recursiveVisualUpdatesExpanded");
			ChainBuilderStats.NativeFieldInfoPtr_nonRecursiveVisualUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "nonRecursiveVisualUpdates");
			ChainBuilderStats.NativeFieldInfoPtr_dirtyProcessed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "dirtyProcessed");
			ChainBuilderStats.NativeFieldInfoPtr_nudgeTransformed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "nudgeTransformed");
			ChainBuilderStats.NativeFieldInfoPtr_boneTransformed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "boneTransformed");
			ChainBuilderStats.NativeFieldInfoPtr_skipTransformed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "skipTransformed");
			ChainBuilderStats.NativeFieldInfoPtr_visualUpdateTransformed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "visualUpdateTransformed");
			ChainBuilderStats.NativeFieldInfoPtr_updatedMeshAllocations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "updatedMeshAllocations");
			ChainBuilderStats.NativeFieldInfoPtr_newMeshAllocations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "newMeshAllocations");
			ChainBuilderStats.NativeFieldInfoPtr_groupTransformElementsChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "groupTransformElementsChanged");
			ChainBuilderStats.NativeFieldInfoPtr_immedateRenderersActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "immedateRenderersActive");
			ChainBuilderStats.NativeFieldInfoPtr_textUpdates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, "textUpdates");
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x000BF40C File Offset: 0x000BD60C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ChainBuilderStats>.NativeClassPtr, ref this));
		}

		// Token: 0x04001C3E RID: 7230
		private static readonly IntPtr NativeFieldInfoPtr_elementsAdded;

		// Token: 0x04001C3F RID: 7231
		private static readonly IntPtr NativeFieldInfoPtr_elementsRemoved;

		// Token: 0x04001C40 RID: 7232
		private static readonly IntPtr NativeFieldInfoPtr_recursiveClipUpdates;

		// Token: 0x04001C41 RID: 7233
		private static readonly IntPtr NativeFieldInfoPtr_recursiveClipUpdatesExpanded;

		// Token: 0x04001C42 RID: 7234
		private static readonly IntPtr NativeFieldInfoPtr_nonRecursiveClipUpdates;

		// Token: 0x04001C43 RID: 7235
		private static readonly IntPtr NativeFieldInfoPtr_recursiveTransformUpdates;

		// Token: 0x04001C44 RID: 7236
		private static readonly IntPtr NativeFieldInfoPtr_recursiveTransformUpdatesExpanded;

		// Token: 0x04001C45 RID: 7237
		private static readonly IntPtr NativeFieldInfoPtr_recursiveOpacityUpdates;

		// Token: 0x04001C46 RID: 7238
		private static readonly IntPtr NativeFieldInfoPtr_recursiveOpacityUpdatesExpanded;

		// Token: 0x04001C47 RID: 7239
		private static readonly IntPtr NativeFieldInfoPtr_colorUpdates;

		// Token: 0x04001C48 RID: 7240
		private static readonly IntPtr NativeFieldInfoPtr_colorUpdatesExpanded;

		// Token: 0x04001C49 RID: 7241
		private static readonly IntPtr NativeFieldInfoPtr_recursiveVisualUpdates;

		// Token: 0x04001C4A RID: 7242
		private static readonly IntPtr NativeFieldInfoPtr_recursiveVisualUpdatesExpanded;

		// Token: 0x04001C4B RID: 7243
		private static readonly IntPtr NativeFieldInfoPtr_nonRecursiveVisualUpdates;

		// Token: 0x04001C4C RID: 7244
		private static readonly IntPtr NativeFieldInfoPtr_dirtyProcessed;

		// Token: 0x04001C4D RID: 7245
		private static readonly IntPtr NativeFieldInfoPtr_nudgeTransformed;

		// Token: 0x04001C4E RID: 7246
		private static readonly IntPtr NativeFieldInfoPtr_boneTransformed;

		// Token: 0x04001C4F RID: 7247
		private static readonly IntPtr NativeFieldInfoPtr_skipTransformed;

		// Token: 0x04001C50 RID: 7248
		private static readonly IntPtr NativeFieldInfoPtr_visualUpdateTransformed;

		// Token: 0x04001C51 RID: 7249
		private static readonly IntPtr NativeFieldInfoPtr_updatedMeshAllocations;

		// Token: 0x04001C52 RID: 7250
		private static readonly IntPtr NativeFieldInfoPtr_newMeshAllocations;

		// Token: 0x04001C53 RID: 7251
		private static readonly IntPtr NativeFieldInfoPtr_groupTransformElementsChanged;

		// Token: 0x04001C54 RID: 7252
		private static readonly IntPtr NativeFieldInfoPtr_immedateRenderersActive;

		// Token: 0x04001C55 RID: 7253
		private static readonly IntPtr NativeFieldInfoPtr_textUpdates;

		// Token: 0x04001C56 RID: 7254
		[FieldOffset(0)]
		public uint elementsAdded;

		// Token: 0x04001C57 RID: 7255
		[FieldOffset(4)]
		public uint elementsRemoved;

		// Token: 0x04001C58 RID: 7256
		[FieldOffset(8)]
		public uint recursiveClipUpdates;

		// Token: 0x04001C59 RID: 7257
		[FieldOffset(12)]
		public uint recursiveClipUpdatesExpanded;

		// Token: 0x04001C5A RID: 7258
		[FieldOffset(16)]
		public uint nonRecursiveClipUpdates;

		// Token: 0x04001C5B RID: 7259
		[FieldOffset(20)]
		public uint recursiveTransformUpdates;

		// Token: 0x04001C5C RID: 7260
		[FieldOffset(24)]
		public uint recursiveTransformUpdatesExpanded;

		// Token: 0x04001C5D RID: 7261
		[FieldOffset(28)]
		public uint recursiveOpacityUpdates;

		// Token: 0x04001C5E RID: 7262
		[FieldOffset(32)]
		public uint recursiveOpacityUpdatesExpanded;

		// Token: 0x04001C5F RID: 7263
		[FieldOffset(36)]
		public uint colorUpdates;

		// Token: 0x04001C60 RID: 7264
		[FieldOffset(40)]
		public uint colorUpdatesExpanded;

		// Token: 0x04001C61 RID: 7265
		[FieldOffset(44)]
		public uint recursiveVisualUpdates;

		// Token: 0x04001C62 RID: 7266
		[FieldOffset(48)]
		public uint recursiveVisualUpdatesExpanded;

		// Token: 0x04001C63 RID: 7267
		[FieldOffset(52)]
		public uint nonRecursiveVisualUpdates;

		// Token: 0x04001C64 RID: 7268
		[FieldOffset(56)]
		public uint dirtyProcessed;

		// Token: 0x04001C65 RID: 7269
		[FieldOffset(60)]
		public uint nudgeTransformed;

		// Token: 0x04001C66 RID: 7270
		[FieldOffset(64)]
		public uint boneTransformed;

		// Token: 0x04001C67 RID: 7271
		[FieldOffset(68)]
		public uint skipTransformed;

		// Token: 0x04001C68 RID: 7272
		[FieldOffset(72)]
		public uint visualUpdateTransformed;

		// Token: 0x04001C69 RID: 7273
		[FieldOffset(76)]
		public uint updatedMeshAllocations;

		// Token: 0x04001C6A RID: 7274
		[FieldOffset(80)]
		public uint newMeshAllocations;

		// Token: 0x04001C6B RID: 7275
		[FieldOffset(84)]
		public uint groupTransformElementsChanged;

		// Token: 0x04001C6C RID: 7276
		[FieldOffset(88)]
		public uint immedateRenderersActive;

		// Token: 0x04001C6D RID: 7277
		[FieldOffset(92)]
		public uint textUpdates;
	}
}
