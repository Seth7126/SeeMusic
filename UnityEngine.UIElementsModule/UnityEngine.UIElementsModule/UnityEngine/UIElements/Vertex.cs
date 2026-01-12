using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000252 RID: 594
	[StructLayout(2)]
	public struct Vertex
	{
		// Token: 0x06001E68 RID: 7784 RVA: 0x0008F3C8 File Offset: 0x0008D5C8
		// Note: this type is marked as 'beforefieldinit'.
		static Vertex()
		{
			Il2CppClassPointerStore<Vertex>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Vertex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vertex>.NativeClassPtr);
			Vertex.NativeFieldInfoPtr_nearZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "nearZ");
			Vertex.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "position");
			Vertex.NativeFieldInfoPtr_tint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "tint");
			Vertex.NativeFieldInfoPtr_uv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "uv");
			Vertex.NativeFieldInfoPtr_xformClipPages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "xformClipPages");
			Vertex.NativeFieldInfoPtr_ids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "ids");
			Vertex.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "flags");
			Vertex.NativeFieldInfoPtr_opacityColorPages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "opacityColorPages");
			Vertex.NativeFieldInfoPtr_circle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "circle");
			Vertex.NativeFieldInfoPtr_textureId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vertex>.NativeClassPtr, "textureId");
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x0008F4C0 File Offset: 0x0008D6C0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vertex>.NativeClassPtr, ref this));
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x0008F4D4 File Offset: 0x0008D6D4
		// (set) Token: 0x06001E6B RID: 7787 RVA: 0x0008F4F2 File Offset: 0x0008D6F2
		public unsafe static float nearZ
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Vertex.NativeFieldInfoPtr_nearZ, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vertex.NativeFieldInfoPtr_nearZ, (void*)(&value));
			}
		}

		// Token: 0x040014DC RID: 5340
		private static readonly IntPtr NativeFieldInfoPtr_nearZ;

		// Token: 0x040014DD RID: 5341
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x040014DE RID: 5342
		private static readonly IntPtr NativeFieldInfoPtr_tint;

		// Token: 0x040014DF RID: 5343
		private static readonly IntPtr NativeFieldInfoPtr_uv;

		// Token: 0x040014E0 RID: 5344
		private static readonly IntPtr NativeFieldInfoPtr_xformClipPages;

		// Token: 0x040014E1 RID: 5345
		private static readonly IntPtr NativeFieldInfoPtr_ids;

		// Token: 0x040014E2 RID: 5346
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x040014E3 RID: 5347
		private static readonly IntPtr NativeFieldInfoPtr_opacityColorPages;

		// Token: 0x040014E4 RID: 5348
		private static readonly IntPtr NativeFieldInfoPtr_circle;

		// Token: 0x040014E5 RID: 5349
		private static readonly IntPtr NativeFieldInfoPtr_textureId;

		// Token: 0x040014E6 RID: 5350
		[FieldOffset(0)]
		public Vector3 position;

		// Token: 0x040014E7 RID: 5351
		[FieldOffset(12)]
		public Color32 tint;

		// Token: 0x040014E8 RID: 5352
		[FieldOffset(16)]
		public Vector2 uv;

		// Token: 0x040014E9 RID: 5353
		[FieldOffset(24)]
		public Color32 xformClipPages;

		// Token: 0x040014EA RID: 5354
		[FieldOffset(28)]
		public Color32 ids;

		// Token: 0x040014EB RID: 5355
		[FieldOffset(32)]
		public Color32 flags;

		// Token: 0x040014EC RID: 5356
		[FieldOffset(36)]
		public Color32 opacityColorPages;

		// Token: 0x040014ED RID: 5357
		[FieldOffset(40)]
		public Vector4 circle;

		// Token: 0x040014EE RID: 5358
		[FieldOffset(56)]
		public float textureId;
	}
}
