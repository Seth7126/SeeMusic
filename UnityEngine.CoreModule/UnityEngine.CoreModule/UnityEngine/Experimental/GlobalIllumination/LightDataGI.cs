using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x0200099B RID: 2459
	[StructLayout(2)]
	public struct LightDataGI
	{
		// Token: 0x0600341D RID: 13341 RVA: 0x000A9F20 File Offset: 0x000A8120
		[CallerCount(0)]
		public unsafe void Init(ref DirectionalLight light, ref Cookie cookie)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_DirectionalLight_byref_Cookie_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x000A9F7C File Offset: 0x000A817C
		[CallerCount(0)]
		public unsafe void Init(ref PointLight light, ref Cookie cookie)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_PointLight_byref_Cookie_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x000A9FD8 File Offset: 0x000A81D8
		[CallerCount(0)]
		public unsafe void Init(ref SpotLight light, ref Cookie cookie)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_SpotLight_byref_Cookie_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000AA034 File Offset: 0x000A8234
		[CallerCount(0)]
		public unsafe void Init(ref RectangleLight light, ref Cookie cookie)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_RectangleLight_byref_Cookie_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x000AA090 File Offset: 0x000A8290
		[CallerCount(0)]
		public unsafe void Init(ref DiscLight light, ref Cookie cookie)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_DiscLight_byref_Cookie_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x000AA0EC File Offset: 0x000A82EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846488, RefRangeEnd = 846489, XrefRangeStart = 846488, XrefRangeEnd = 846488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(ref DirectionalLight light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_DirectionalLight_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x000AA134 File Offset: 0x000A8334
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846489, RefRangeEnd = 846490, XrefRangeStart = 846489, XrefRangeEnd = 846489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(ref PointLight light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_PointLight_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x000AA17C File Offset: 0x000A837C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846490, RefRangeEnd = 846491, XrefRangeStart = 846490, XrefRangeEnd = 846490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(ref SpotLight light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &light;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_SpotLight_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x000AA1C4 File Offset: 0x000A83C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846491, RefRangeEnd = 846493, XrefRangeStart = 846491, XrefRangeEnd = 846491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitNoBake(int lightInstanceID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lightInstanceID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDataGI.NativeMethodInfoPtr_InitNoBake_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x000AA20C File Offset: 0x000A840C
		// Note: this type is marked as 'beforefieldinit'.
		static LightDataGI()
		{
			Il2CppClassPointerStore<LightDataGI>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.GlobalIllumination", "LightDataGI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr);
			LightDataGI.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "instanceID");
			LightDataGI.NativeFieldInfoPtr_cookieID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "cookieID");
			LightDataGI.NativeFieldInfoPtr_cookieScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "cookieScale");
			LightDataGI.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "color");
			LightDataGI.NativeFieldInfoPtr_indirectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "indirectColor");
			LightDataGI.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "orientation");
			LightDataGI.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "position");
			LightDataGI.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "range");
			LightDataGI.NativeFieldInfoPtr_coneAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "coneAngle");
			LightDataGI.NativeFieldInfoPtr_innerConeAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "innerConeAngle");
			LightDataGI.NativeFieldInfoPtr_shape0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "shape0");
			LightDataGI.NativeFieldInfoPtr_shape1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "shape1");
			LightDataGI.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "type");
			LightDataGI.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "mode");
			LightDataGI.NativeFieldInfoPtr_shadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "shadow");
			LightDataGI.NativeFieldInfoPtr_falloff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, "falloff");
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_DirectionalLight_byref_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667191);
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_PointLight_byref_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667192);
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_SpotLight_byref_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667193);
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_RectangleLight_byref_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667194);
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_DiscLight_byref_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667195);
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_DirectionalLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667196);
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_PointLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667197);
			LightDataGI.NativeMethodInfoPtr_Init_Public_Void_byref_SpotLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667198);
			LightDataGI.NativeMethodInfoPtr_InitNoBake_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, 100667199);
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x000AA430 File Offset: 0x000A8630
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightDataGI>.NativeClassPtr, ref this));
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x000AA444 File Offset: 0x000A8644
		public void Init(ref SpotLightBoxShape light, ref Cookie cookie)
		{
			this.instanceID = light.instanceID;
			this.cookieID = cookie.instanceID;
			this.cookieScale = cookie.scale;
			this.color = light.color;
			this.indirectColor = light.indirectColor;
			this.orientation = light.orientation;
			this.position = light.position;
			this.range = light.range;
			this.coneAngle = 0f;
			this.innerConeAngle = 0f;
			this.shape0 = light.width;
			this.shape1 = light.height;
			this.type = LightType.SpotBoxShape;
			this.mode = light.mode;
			this.shadow = (light.shadow ? 1 : 0);
			this.falloff = FalloffType.Undefined;
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x000AA510 File Offset: 0x000A8710
		public void Init(ref SpotLightPyramidShape light, ref Cookie cookie)
		{
			this.instanceID = light.instanceID;
			this.cookieID = cookie.instanceID;
			this.cookieScale = cookie.scale;
			this.color = light.color;
			this.indirectColor = light.indirectColor;
			this.orientation = light.orientation;
			this.position = light.position;
			this.range = light.range;
			this.coneAngle = light.angle;
			this.innerConeAngle = 0f;
			this.shape0 = light.aspectRatio;
			this.shape1 = 0f;
			this.type = LightType.SpotPyramidShape;
			this.mode = light.mode;
			this.shadow = (light.shadow ? 1 : 0);
			this.falloff = light.falloff;
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x000AA5E0 File Offset: 0x000A87E0
		public void Init(ref RectangleLight light)
		{
			Cookie cookie = Cookie.Defaults();
			this.Init(ref light, ref cookie);
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x000AA600 File Offset: 0x000A8800
		public void Init(ref DiscLight light)
		{
			Cookie cookie = Cookie.Defaults();
			this.Init(ref light, ref cookie);
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x000AA620 File Offset: 0x000A8820
		public void Init(ref SpotLightBoxShape light)
		{
			Cookie cookie = Cookie.Defaults();
			this.Init(ref light, ref cookie);
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x000AA640 File Offset: 0x000A8840
		public void Init(ref SpotLightPyramidShape light)
		{
			Cookie cookie = Cookie.Defaults();
			this.Init(ref light, ref cookie);
		}

		// Token: 0x040021BA RID: 8634
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x040021BB RID: 8635
		private static readonly IntPtr NativeFieldInfoPtr_cookieID;

		// Token: 0x040021BC RID: 8636
		private static readonly IntPtr NativeFieldInfoPtr_cookieScale;

		// Token: 0x040021BD RID: 8637
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x040021BE RID: 8638
		private static readonly IntPtr NativeFieldInfoPtr_indirectColor;

		// Token: 0x040021BF RID: 8639
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x040021C0 RID: 8640
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x040021C1 RID: 8641
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x040021C2 RID: 8642
		private static readonly IntPtr NativeFieldInfoPtr_coneAngle;

		// Token: 0x040021C3 RID: 8643
		private static readonly IntPtr NativeFieldInfoPtr_innerConeAngle;

		// Token: 0x040021C4 RID: 8644
		private static readonly IntPtr NativeFieldInfoPtr_shape0;

		// Token: 0x040021C5 RID: 8645
		private static readonly IntPtr NativeFieldInfoPtr_shape1;

		// Token: 0x040021C6 RID: 8646
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040021C7 RID: 8647
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x040021C8 RID: 8648
		private static readonly IntPtr NativeFieldInfoPtr_shadow;

		// Token: 0x040021C9 RID: 8649
		private static readonly IntPtr NativeFieldInfoPtr_falloff;

		// Token: 0x040021CA RID: 8650
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_DirectionalLight_byref_Cookie_0;

		// Token: 0x040021CB RID: 8651
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_PointLight_byref_Cookie_0;

		// Token: 0x040021CC RID: 8652
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_SpotLight_byref_Cookie_0;

		// Token: 0x040021CD RID: 8653
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_RectangleLight_byref_Cookie_0;

		// Token: 0x040021CE RID: 8654
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_DiscLight_byref_Cookie_0;

		// Token: 0x040021CF RID: 8655
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_DirectionalLight_0;

		// Token: 0x040021D0 RID: 8656
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_PointLight_0;

		// Token: 0x040021D1 RID: 8657
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_byref_SpotLight_0;

		// Token: 0x040021D2 RID: 8658
		private static readonly IntPtr NativeMethodInfoPtr_InitNoBake_Public_Void_Int32_0;

		// Token: 0x040021D3 RID: 8659
		[FieldOffset(0)]
		public int instanceID;

		// Token: 0x040021D4 RID: 8660
		[FieldOffset(4)]
		public int cookieID;

		// Token: 0x040021D5 RID: 8661
		[FieldOffset(8)]
		public float cookieScale;

		// Token: 0x040021D6 RID: 8662
		[FieldOffset(12)]
		public LinearColor color;

		// Token: 0x040021D7 RID: 8663
		[FieldOffset(28)]
		public LinearColor indirectColor;

		// Token: 0x040021D8 RID: 8664
		[FieldOffset(44)]
		public Quaternion orientation;

		// Token: 0x040021D9 RID: 8665
		[FieldOffset(60)]
		public Vector3 position;

		// Token: 0x040021DA RID: 8666
		[FieldOffset(72)]
		public float range;

		// Token: 0x040021DB RID: 8667
		[FieldOffset(76)]
		public float coneAngle;

		// Token: 0x040021DC RID: 8668
		[FieldOffset(80)]
		public float innerConeAngle;

		// Token: 0x040021DD RID: 8669
		[FieldOffset(84)]
		public float shape0;

		// Token: 0x040021DE RID: 8670
		[FieldOffset(88)]
		public float shape1;

		// Token: 0x040021DF RID: 8671
		[FieldOffset(92)]
		public LightType type;

		// Token: 0x040021E0 RID: 8672
		[FieldOffset(93)]
		public LightMode mode;

		// Token: 0x040021E1 RID: 8673
		[FieldOffset(94)]
		public byte shadow;

		// Token: 0x040021E2 RID: 8674
		[FieldOffset(95)]
		public FalloffType falloff;
	}
}
