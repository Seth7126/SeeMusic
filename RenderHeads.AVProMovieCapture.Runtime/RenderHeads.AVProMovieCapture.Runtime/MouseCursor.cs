using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200001D RID: 29
	public class MouseCursor : MonoBehaviour
	{
		// Token: 0x0600029E RID: 670 RVA: 0x0000DA30 File Offset: 0x0000BC30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051117, XrefRangeEnd = 1051127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCursor.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000DA74 File Offset: 0x0000BC74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051127, XrefRangeEnd = 1051137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(Texture2D texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCursor.NativeMethodInfoPtr_SetTexture_Public_Void_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000DAD0 File Offset: 0x0000BCD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051137, XrefRangeEnd = 1051145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCursor.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000DB14 File Offset: 0x0000BD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051145, XrefRangeEnd = 1051148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseCursor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCursor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000DB60 File Offset: 0x0000BD60
		// Note: this type is marked as 'beforefieldinit'.
		static MouseCursor()
		{
			Il2CppClassPointerStore<MouseCursor>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "MouseCursor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr);
			MouseCursor.NativeFieldInfoPtr__texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, "_texture");
			MouseCursor.NativeFieldInfoPtr__hotspotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, "_hotspotOffset");
			MouseCursor.NativeFieldInfoPtr__sizeScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, "_sizeScale");
			MouseCursor.NativeFieldInfoPtr__depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, "_depth");
			MouseCursor.NativeFieldInfoPtr__content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, "_content");
			MouseCursor.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, 100663573);
			MouseCursor.NativeMethodInfoPtr_SetTexture_Public_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, 100663574);
			MouseCursor.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, 100663575);
			MouseCursor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCursor>.NativeClassPtr, 100663576);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002638 File Offset: 0x00000838
		public MouseCursor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000DC44 File Offset: 0x0000BE44
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000DC78 File Offset: 0x0000BE78
		public unsafe Texture2D _texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000DCC8 File Offset: 0x0000BEC8
		public unsafe Vector2 _hotspotOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__hotspotOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__hotspotOffset)) = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000DCEC File Offset: 0x0000BEEC
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000DD14 File Offset: 0x0000BF14
		public unsafe int _sizeScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__sizeScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__sizeScale)) = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000DD38 File Offset: 0x0000BF38
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000DD60 File Offset: 0x0000BF60
		public unsafe int _depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__depth)) = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000DD84 File Offset: 0x0000BF84
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public unsafe GUIContent _content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseCursor.NativeFieldInfoPtr__content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeFieldInfoPtr__texture;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeFieldInfoPtr__hotspotOffset;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeFieldInfoPtr__sizeScale;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeFieldInfoPtr__depth;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeFieldInfoPtr__content;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_Texture2D_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
