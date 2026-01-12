using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008AC RID: 2220
	[StructLayout(2)]
	public struct SphericalHarmonicsL2
	{
		// Token: 0x1700065E RID: 1630
		public unsafe float this[int rgb, int coefficient]
		{
			[CallerCount(57)]
			[CachedScanResults(RefRangeStart = 842965, RefRangeEnd = 843022, XrefRangeStart = 842965, XrefRangeEnd = 842965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rgb;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coefficient;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2.NativeMethodInfoPtr_get_Item_Public_get_Single_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 843022, RefRangeEnd = 843046, XrefRangeStart = 843022, XrefRangeEnd = 843022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rgb;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coefficient;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x00090DC4 File Offset: 0x0008EFC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843046, XrefRangeEnd = 843073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x00090E08 File Offset: 0x0008F008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843073, XrefRangeEnd = 843077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x00090E60 File Offset: 0x0008F060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843077, XrefRangeEnd = 843078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(SphericalHarmonicsL2 other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SphericalHarmonicsL2_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x00090EB4 File Offset: 0x0008F0B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843078, RefRangeEnd = 843080, XrefRangeStart = 843078, XrefRangeEnd = 843078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(SphericalHarmonicsL2 lhs, SphericalHarmonicsL2 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SphericalHarmonicsL2_SphericalHarmonicsL2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x00090F1C File Offset: 0x0008F11C
		// Note: this type is marked as 'beforefieldinit'.
		static SphericalHarmonicsL2()
		{
			Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "SphericalHarmonicsL2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr);
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr0");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr1");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr2");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr3");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr4");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr5");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr6");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr7");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shr8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shr8");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg0");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg1");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg2");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg3");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg4");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg5");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg6");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg7");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shg8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shg8");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb0");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb1");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb2");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb3");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb4");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb5");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb6");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb7");
			SphericalHarmonicsL2.NativeFieldInfoPtr_shb8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, "shb8");
			SphericalHarmonicsL2.NativeMethodInfoPtr_get_Item_Public_get_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, 100666585);
			SphericalHarmonicsL2.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, 100666586);
			SphericalHarmonicsL2.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, 100666587);
			SphericalHarmonicsL2.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, 100666588);
			SphericalHarmonicsL2.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SphericalHarmonicsL2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, 100666589);
			SphericalHarmonicsL2.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SphericalHarmonicsL2_SphericalHarmonicsL2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, 100666590);
			SphericalHarmonicsL2.EvaluateInternalDelegateField = IL2CPP.ResolveICall<SphericalHarmonicsL2.EvaluateInternalDelegate>("UnityEngine.Rendering.SphericalHarmonicsL2::EvaluateInternal");
			SphericalHarmonicsL2.SetZero_InjectedDelegateField = IL2CPP.ResolveICall<SphericalHarmonicsL2.SetZero_InjectedDelegate>("UnityEngine.Rendering.SphericalHarmonicsL2::SetZero_Injected");
			SphericalHarmonicsL2.AddAmbientLight_InjectedDelegateField = IL2CPP.ResolveICall<SphericalHarmonicsL2.AddAmbientLight_InjectedDelegate>("UnityEngine.Rendering.SphericalHarmonicsL2::AddAmbientLight_Injected");
			SphericalHarmonicsL2.AddDirectionalLightInternal_InjectedDelegateField = IL2CPP.ResolveICall<SphericalHarmonicsL2.AddDirectionalLightInternal_InjectedDelegate>("UnityEngine.Rendering.SphericalHarmonicsL2::AddDirectionalLightInternal_Injected");
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x0009121C File Offset: 0x0008F41C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SphericalHarmonicsL2>.NativeClassPtr, ref this));
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x0009122E File Offset: 0x0008F42E
		public void Clear()
		{
			this.SetZero();
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x00091238 File Offset: 0x0008F438
		public void SetZero()
		{
			SphericalHarmonicsL2.SetZero_Injected(ref this);
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x00091240 File Offset: 0x0008F440
		public void AddAmbientLight(Color color)
		{
			SphericalHarmonicsL2.AddAmbientLight_Injected(ref this, ref color);
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x0009124C File Offset: 0x0008F44C
		public void AddDirectionalLight(Vector3 direction, Color color, float intensity)
		{
			Color color2 = color * (2f * intensity);
			SphericalHarmonicsL2.AddDirectionalLightInternal(ref this, direction, color2);
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x00091271 File Offset: 0x0008F471
		public static void AddDirectionalLightInternal(ref SphericalHarmonicsL2 sh, Vector3 direction, Color color)
		{
			SphericalHarmonicsL2.AddDirectionalLightInternal_Injected(ref sh, ref direction, ref color);
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x00091280 File Offset: 0x0008F480
		public void Evaluate(Il2CppStructArray<Vector3> directions, Il2CppStructArray<Color> results)
		{
			bool flag = directions == null;
			if (flag)
			{
				throw new ArgumentNullException("directions");
			}
			bool flag2 = results == null;
			if (flag2)
			{
				throw new ArgumentNullException("results");
			}
			bool flag3 = directions.Length == 0;
			if (!flag3)
			{
				bool flag4 = directions.Length != results.Length;
				if (flag4)
				{
					throw new ArgumentException("Length of the directions array and the results array must match.");
				}
				SphericalHarmonicsL2.EvaluateInternal(ref this, directions, results);
			}
		}

		// Token: 0x06002D78 RID: 11640 RVA: 0x000912E2 File Offset: 0x0008F4E2
		public static void EvaluateInternal(ref SphericalHarmonicsL2 sh, Il2CppStructArray<Vector3> directions, [Out] Il2CppStructArray<Color> results)
		{
			SphericalHarmonicsL2.EvaluateInternalDelegateField(ref sh, IL2CPP.Il2CppObjectBaseToPtr(directions), IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x00091304 File Offset: 0x0008F504
		public static SphericalHarmonicsL2 operator *(SphericalHarmonicsL2 lhs, float rhs)
		{
			return new SphericalHarmonicsL2
			{
				shr0 = lhs.shr0 * rhs,
				shr1 = lhs.shr1 * rhs,
				shr2 = lhs.shr2 * rhs,
				shr3 = lhs.shr3 * rhs,
				shr4 = lhs.shr4 * rhs,
				shr5 = lhs.shr5 * rhs,
				shr6 = lhs.shr6 * rhs,
				shr7 = lhs.shr7 * rhs,
				shr8 = lhs.shr8 * rhs,
				shg0 = lhs.shg0 * rhs,
				shg1 = lhs.shg1 * rhs,
				shg2 = lhs.shg2 * rhs,
				shg3 = lhs.shg3 * rhs,
				shg4 = lhs.shg4 * rhs,
				shg5 = lhs.shg5 * rhs,
				shg6 = lhs.shg6 * rhs,
				shg7 = lhs.shg7 * rhs,
				shg8 = lhs.shg8 * rhs,
				shb0 = lhs.shb0 * rhs,
				shb1 = lhs.shb1 * rhs,
				shb2 = lhs.shb2 * rhs,
				shb3 = lhs.shb3 * rhs,
				shb4 = lhs.shb4 * rhs,
				shb5 = lhs.shb5 * rhs,
				shb6 = lhs.shb6 * rhs,
				shb7 = lhs.shb7 * rhs,
				shb8 = lhs.shb8 * rhs
			};
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x000914B4 File Offset: 0x0008F6B4
		public static SphericalHarmonicsL2 operator *(float lhs, SphericalHarmonicsL2 rhs)
		{
			return new SphericalHarmonicsL2
			{
				shr0 = rhs.shr0 * lhs,
				shr1 = rhs.shr1 * lhs,
				shr2 = rhs.shr2 * lhs,
				shr3 = rhs.shr3 * lhs,
				shr4 = rhs.shr4 * lhs,
				shr5 = rhs.shr5 * lhs,
				shr6 = rhs.shr6 * lhs,
				shr7 = rhs.shr7 * lhs,
				shr8 = rhs.shr8 * lhs,
				shg0 = rhs.shg0 * lhs,
				shg1 = rhs.shg1 * lhs,
				shg2 = rhs.shg2 * lhs,
				shg3 = rhs.shg3 * lhs,
				shg4 = rhs.shg4 * lhs,
				shg5 = rhs.shg5 * lhs,
				shg6 = rhs.shg6 * lhs,
				shg7 = rhs.shg7 * lhs,
				shg8 = rhs.shg8 * lhs,
				shb0 = rhs.shb0 * lhs,
				shb1 = rhs.shb1 * lhs,
				shb2 = rhs.shb2 * lhs,
				shb3 = rhs.shb3 * lhs,
				shb4 = rhs.shb4 * lhs,
				shb5 = rhs.shb5 * lhs,
				shb6 = rhs.shb6 * lhs,
				shb7 = rhs.shb7 * lhs,
				shb8 = rhs.shb8 * lhs
			};
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x00091664 File Offset: 0x0008F864
		public static SphericalHarmonicsL2 operator +(SphericalHarmonicsL2 lhs, SphericalHarmonicsL2 rhs)
		{
			return new SphericalHarmonicsL2
			{
				shr0 = lhs.shr0 + rhs.shr0,
				shr1 = lhs.shr1 + rhs.shr1,
				shr2 = lhs.shr2 + rhs.shr2,
				shr3 = lhs.shr3 + rhs.shr3,
				shr4 = lhs.shr4 + rhs.shr4,
				shr5 = lhs.shr5 + rhs.shr5,
				shr6 = lhs.shr6 + rhs.shr6,
				shr7 = lhs.shr7 + rhs.shr7,
				shr8 = lhs.shr8 + rhs.shr8,
				shg0 = lhs.shg0 + rhs.shg0,
				shg1 = lhs.shg1 + rhs.shg1,
				shg2 = lhs.shg2 + rhs.shg2,
				shg3 = lhs.shg3 + rhs.shg3,
				shg4 = lhs.shg4 + rhs.shg4,
				shg5 = lhs.shg5 + rhs.shg5,
				shg6 = lhs.shg6 + rhs.shg6,
				shg7 = lhs.shg7 + rhs.shg7,
				shg8 = lhs.shg8 + rhs.shg8,
				shb0 = lhs.shb0 + rhs.shb0,
				shb1 = lhs.shb1 + rhs.shb1,
				shb2 = lhs.shb2 + rhs.shb2,
				shb3 = lhs.shb3 + rhs.shb3,
				shb4 = lhs.shb4 + rhs.shb4,
				shb5 = lhs.shb5 + rhs.shb5,
				shb6 = lhs.shb6 + rhs.shb6,
				shb7 = lhs.shb7 + rhs.shb7,
				shb8 = lhs.shb8 + rhs.shb8
			};
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x0009189C File Offset: 0x0008FA9C
		public static bool operator !=(SphericalHarmonicsL2 lhs, SphericalHarmonicsL2 rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x000918B8 File Offset: 0x0008FAB8
		public static void SetZero_Injected(ref SphericalHarmonicsL2 _unity_self)
		{
			SphericalHarmonicsL2.SetZero_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x000918C8 File Offset: 0x0008FAC8
		public static void AddAmbientLight_Injected(ref SphericalHarmonicsL2 _unity_self, ref Color color)
		{
			SphericalHarmonicsL2.AddAmbientLight_InjectedDelegateField(ref _unity_self, ref color);
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x000918DC File Offset: 0x0008FADC
		public static void AddDirectionalLightInternal_Injected(ref SphericalHarmonicsL2 sh, ref Vector3 direction, ref Color color)
		{
			SphericalHarmonicsL2.AddDirectionalLightInternal_InjectedDelegateField(ref sh, ref direction, ref color);
		}

		// Token: 0x04001B77 RID: 7031
		private static readonly IntPtr NativeFieldInfoPtr_shr0;

		// Token: 0x04001B78 RID: 7032
		private static readonly IntPtr NativeFieldInfoPtr_shr1;

		// Token: 0x04001B79 RID: 7033
		private static readonly IntPtr NativeFieldInfoPtr_shr2;

		// Token: 0x04001B7A RID: 7034
		private static readonly IntPtr NativeFieldInfoPtr_shr3;

		// Token: 0x04001B7B RID: 7035
		private static readonly IntPtr NativeFieldInfoPtr_shr4;

		// Token: 0x04001B7C RID: 7036
		private static readonly IntPtr NativeFieldInfoPtr_shr5;

		// Token: 0x04001B7D RID: 7037
		private static readonly IntPtr NativeFieldInfoPtr_shr6;

		// Token: 0x04001B7E RID: 7038
		private static readonly IntPtr NativeFieldInfoPtr_shr7;

		// Token: 0x04001B7F RID: 7039
		private static readonly IntPtr NativeFieldInfoPtr_shr8;

		// Token: 0x04001B80 RID: 7040
		private static readonly IntPtr NativeFieldInfoPtr_shg0;

		// Token: 0x04001B81 RID: 7041
		private static readonly IntPtr NativeFieldInfoPtr_shg1;

		// Token: 0x04001B82 RID: 7042
		private static readonly IntPtr NativeFieldInfoPtr_shg2;

		// Token: 0x04001B83 RID: 7043
		private static readonly IntPtr NativeFieldInfoPtr_shg3;

		// Token: 0x04001B84 RID: 7044
		private static readonly IntPtr NativeFieldInfoPtr_shg4;

		// Token: 0x04001B85 RID: 7045
		private static readonly IntPtr NativeFieldInfoPtr_shg5;

		// Token: 0x04001B86 RID: 7046
		private static readonly IntPtr NativeFieldInfoPtr_shg6;

		// Token: 0x04001B87 RID: 7047
		private static readonly IntPtr NativeFieldInfoPtr_shg7;

		// Token: 0x04001B88 RID: 7048
		private static readonly IntPtr NativeFieldInfoPtr_shg8;

		// Token: 0x04001B89 RID: 7049
		private static readonly IntPtr NativeFieldInfoPtr_shb0;

		// Token: 0x04001B8A RID: 7050
		private static readonly IntPtr NativeFieldInfoPtr_shb1;

		// Token: 0x04001B8B RID: 7051
		private static readonly IntPtr NativeFieldInfoPtr_shb2;

		// Token: 0x04001B8C RID: 7052
		private static readonly IntPtr NativeFieldInfoPtr_shb3;

		// Token: 0x04001B8D RID: 7053
		private static readonly IntPtr NativeFieldInfoPtr_shb4;

		// Token: 0x04001B8E RID: 7054
		private static readonly IntPtr NativeFieldInfoPtr_shb5;

		// Token: 0x04001B8F RID: 7055
		private static readonly IntPtr NativeFieldInfoPtr_shb6;

		// Token: 0x04001B90 RID: 7056
		private static readonly IntPtr NativeFieldInfoPtr_shb7;

		// Token: 0x04001B91 RID: 7057
		private static readonly IntPtr NativeFieldInfoPtr_shb8;

		// Token: 0x04001B92 RID: 7058
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Single_Int32_Int32_0;

		// Token: 0x04001B93 RID: 7059
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_Single_0;

		// Token: 0x04001B94 RID: 7060
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001B95 RID: 7061
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001B96 RID: 7062
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SphericalHarmonicsL2_0;

		// Token: 0x04001B97 RID: 7063
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SphericalHarmonicsL2_SphericalHarmonicsL2_0;

		// Token: 0x04001B98 RID: 7064
		[FieldOffset(0)]
		public float shr0;

		// Token: 0x04001B99 RID: 7065
		[FieldOffset(4)]
		public float shr1;

		// Token: 0x04001B9A RID: 7066
		[FieldOffset(8)]
		public float shr2;

		// Token: 0x04001B9B RID: 7067
		[FieldOffset(12)]
		public float shr3;

		// Token: 0x04001B9C RID: 7068
		[FieldOffset(16)]
		public float shr4;

		// Token: 0x04001B9D RID: 7069
		[FieldOffset(20)]
		public float shr5;

		// Token: 0x04001B9E RID: 7070
		[FieldOffset(24)]
		public float shr6;

		// Token: 0x04001B9F RID: 7071
		[FieldOffset(28)]
		public float shr7;

		// Token: 0x04001BA0 RID: 7072
		[FieldOffset(32)]
		public float shr8;

		// Token: 0x04001BA1 RID: 7073
		[FieldOffset(36)]
		public float shg0;

		// Token: 0x04001BA2 RID: 7074
		[FieldOffset(40)]
		public float shg1;

		// Token: 0x04001BA3 RID: 7075
		[FieldOffset(44)]
		public float shg2;

		// Token: 0x04001BA4 RID: 7076
		[FieldOffset(48)]
		public float shg3;

		// Token: 0x04001BA5 RID: 7077
		[FieldOffset(52)]
		public float shg4;

		// Token: 0x04001BA6 RID: 7078
		[FieldOffset(56)]
		public float shg5;

		// Token: 0x04001BA7 RID: 7079
		[FieldOffset(60)]
		public float shg6;

		// Token: 0x04001BA8 RID: 7080
		[FieldOffset(64)]
		public float shg7;

		// Token: 0x04001BA9 RID: 7081
		[FieldOffset(68)]
		public float shg8;

		// Token: 0x04001BAA RID: 7082
		[FieldOffset(72)]
		public float shb0;

		// Token: 0x04001BAB RID: 7083
		[FieldOffset(76)]
		public float shb1;

		// Token: 0x04001BAC RID: 7084
		[FieldOffset(80)]
		public float shb2;

		// Token: 0x04001BAD RID: 7085
		[FieldOffset(84)]
		public float shb3;

		// Token: 0x04001BAE RID: 7086
		[FieldOffset(88)]
		public float shb4;

		// Token: 0x04001BAF RID: 7087
		[FieldOffset(92)]
		public float shb5;

		// Token: 0x04001BB0 RID: 7088
		[FieldOffset(96)]
		public float shb6;

		// Token: 0x04001BB1 RID: 7089
		[FieldOffset(100)]
		public float shb7;

		// Token: 0x04001BB2 RID: 7090
		[FieldOffset(104)]
		public float shb8;

		// Token: 0x04001BB3 RID: 7091
		private static readonly SphericalHarmonicsL2.EvaluateInternalDelegate EvaluateInternalDelegateField;

		// Token: 0x04001BB4 RID: 7092
		private static readonly SphericalHarmonicsL2.SetZero_InjectedDelegate SetZero_InjectedDelegateField;

		// Token: 0x04001BB5 RID: 7093
		private static readonly SphericalHarmonicsL2.AddAmbientLight_InjectedDelegate AddAmbientLight_InjectedDelegateField;

		// Token: 0x04001BB6 RID: 7094
		private static readonly SphericalHarmonicsL2.AddDirectionalLightInternal_InjectedDelegate AddDirectionalLightInternal_InjectedDelegateField;

		// Token: 0x020008AD RID: 2221
		// (Invoke) Token: 0x06002D81 RID: 11649
		private delegate void EvaluateInternalDelegate(IntPtr sh, IntPtr directions, [Out] IntPtr results);

		// Token: 0x020008AE RID: 2222
		// (Invoke) Token: 0x06002D83 RID: 11651
		private delegate void SetZero_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x020008AF RID: 2223
		// (Invoke) Token: 0x06002D85 RID: 11653
		private delegate void AddAmbientLight_InjectedDelegate(IntPtr _unity_self, IntPtr color);

		// Token: 0x020008B0 RID: 2224
		// (Invoke) Token: 0x06002D87 RID: 11655
		private delegate void AddDirectionalLightInternal_InjectedDelegate(IntPtr sh, IntPtr direction, IntPtr color);
	}
}
